using Microsoft.EntityFrameworkCore;
using InventoryService.Domain;
using InventoryService.Infrastructure;

namespace InventoryService.Infrastructure
{
    public static class InventoryDbInitializer
    {
        public static void Initialize(InventoryDbContext context)
        {
            // Aplicar migrações pendentes
            context.Database.Migrate();

            // Verificar se já existem dados
            if (context.Products.Any())
            {
                return; // DB já foi populado
            }

            // Criar dados iniciais
            var products = new[]
            {
                new Product
                {
                    Name = "Produto A",
                    Description = "Descrição do Produto A",
                    Price = 50.00m,
                    StockQuantity = 100,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Produto B",
                    Description = "Descrição do Produto B",
                    Price = 75.50m,
                    StockQuantity = 50,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Produto C",
                    Description = "Descrição do Produto C",
                    Price = 25.25m,
                    StockQuantity = 200,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                },
                new Product
                {
                    Name = "Produto D",
                    Description = "Descrição do Produto D",
                    Price = 120.00m,
                    StockQuantity = 30,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}
