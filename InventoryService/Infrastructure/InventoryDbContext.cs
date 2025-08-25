using InventoryService.Domain;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure
{
    // Contexto do banco de dados para o serviço de inventário
    public class InventoryDbContext : DbContext
    {
        // Construtor do contexto
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
        {
        }

        // DbSet para acessar a tabela de produtos
        public DbSet<Product> Products { get; set; } = null!;

        // Configuração do modelo de dados
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Products");
                entity.HasKey(p => p.Id); // Define chave primária
                entity.Property(p => p.Name).IsRequired().HasMaxLength(200); // Nome obrigatório com tamanho máximo
                entity.Property(p => p.Description).HasMaxLength(1000); // Descrição com tamanho máximo
                entity.Property(p => p.Price).HasColumnType("decimal(18,2)").IsRequired(); // Preço com precisão decimal
                entity.Property(p => p.StockQuantity).IsRequired(); // Quantidade em estoque obrigatória
                entity.Property(p => p.CreatedAt).IsRequired(); // Data de criação obrigatória
                entity.Property(p => p.UpdatedAt).IsRequired(); // Data de atualização obrigatória
                entity.HasIndex(p => p.Name); // Índice no nome do produto
                entity.HasIndex(p => p.StockQuantity); // Índice na quantidade em estoque
            });
        }

        // Sobrescreve SaveChangesAsync para atualizar automaticamente as datas
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Obtém todas as entidades do tipo Product que foram adicionadas ou modificadas
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is Product && 
                           (e.State == EntityState.Added || e.State == EntityState.Modified));

            // Atualiza as datas de criação e atualização
            foreach (var entityEntry in entries)
            {
                if (entityEntry.State == EntityState.Added)
                {
                    ((Product)entityEntry.Entity).CreatedAt = DateTime.UtcNow; // Define data de criação para novas entidades
                }

                ((Product)entityEntry.Entity).UpdatedAt = DateTime.UtcNow; // Atualiza data de modificação
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
