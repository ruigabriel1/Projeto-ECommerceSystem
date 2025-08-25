using Microsoft.EntityFrameworkCore;
using SalesService.Domain;

namespace SalesService.Infrastructure
{
    /// <summary>
    /// Contexto do banco de dados para o serviço de vendas
    /// Responsável por mapear as entidades para as tabelas do SQL Server
    /// </summary>
    public class SalesDbContext : DbContext
    {
        /// <summary>
        /// Construtor padrão
        /// </summary>
        /// <param name="options">Opções de configuração do DbContext</param>
        public SalesDbContext(DbContextOptions<SalesDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// DbSet para a entidade Order - representa a tabela de pedidos
        /// </summary>
        public DbSet<Order> Orders { get; set; }

        /// <summary>
        /// DbSet para a entidade OrderItem - representa a tabela de itens de pedido
        /// </summary>
        public DbSet<OrderItem> OrderItems { get; set; }

        /// <summary>
        /// Configuração do modelo de dados durante a criação do contexto
        /// </summary>
        /// <param name="modelBuilder">Construtor do modelo</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuração da entidade Order
            modelBuilder.Entity<Order>(entity =>
            {
                // Nome da tabela
                entity.ToTable("Orders");

                // Configuração da chave primária
                entity.HasKey(o => o.Id);

                // Configuração das propriedades
                entity.Property(o => o.CustomerId)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(o => o.CustomerName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(o => o.OrderDate)
                    .IsRequired();

                entity.Property(o => o.Status)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(o => o.TotalAmount)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                entity.Property(o => o.UpdatedAt)
                    .IsRequired();

                // Relacionamento com OrderItems
                entity.HasMany(o => o.Items)
                    .WithOne(i => i.Order)
                    .HasForeignKey(i => i.OrderId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Índices para melhor performance
                entity.HasIndex(o => o.CustomerId);
                entity.HasIndex(o => o.OrderDate);
                entity.HasIndex(o => o.Status);
            });

            // Configuração da entidade OrderItem
            modelBuilder.Entity<OrderItem>(entity =>
            {
                // Nome da tabela
                entity.ToTable("OrderItems");

                // Configuração da chave primária
                entity.HasKey(i => i.Id);

                // Configuração das propriedades
                entity.Property(i => i.ProductName)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(i => i.Quantity)
                    .IsRequired();

                entity.Property(i => i.UnitPrice)
                    .HasColumnType("decimal(18,2)")
                    .IsRequired();

                // Índices para melhor performance
                entity.HasIndex(i => i.ProductId);
                entity.HasIndex(i => i.OrderId);
            });
        }

        /// <summary>
        /// Método para salvar alterações no banco de dados com auditoria de datas
        /// </summary>
        /// <param name="cancellationToken">Token de cancelamento</param>
        /// <returns>Número de registros afetados</returns>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Atualiza automaticamente as datas de atualização
            var entries = ChangeTracker
                .Entries()
                .Where(e => e.Entity is Order && e.State == EntityState.Modified);

            foreach (var entityEntry in entries)
            {
                ((Order)entityEntry.Entity).UpdatedAt = DateTime.UtcNow;
            }

            return await base.SaveChangesAsync(cancellationToken);
        }
    }
}
