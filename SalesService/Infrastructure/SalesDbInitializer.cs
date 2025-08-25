using Microsoft.EntityFrameworkCore;
using SalesService.Domain;
using SalesService.Infrastructure;

namespace SalesService.Infrastructure
{
    public static class SalesDbInitializer
    {
        public static void Initialize(SalesDbContext context)
        {
            // Aplicar migrações pendentes
            context.Database.Migrate();

            // Verificar se já existem dados
            if (context.Orders.Any())
            {
                return; // DB já foi populado
            }

            // Criar dados iniciais
            var orders = new[]
            {
                new Order
                {
                    CustomerId = "customer-001",
                    CustomerName = "João Silva",
                    OrderDate = DateTime.UtcNow.AddDays(-2),
                    Status = "Completed",
                    TotalAmount = 150.50m,
                    UpdatedAt = DateTime.UtcNow,
                    Items = new List<OrderItem>
                    {
                        new OrderItem
                        {
                            ProductId = 1,
                            ProductName = "Produto A",
                            Quantity = 2,
                            UnitPrice = 50.00m
                        },
                        new OrderItem
                        {
                            ProductId = 2,
                            ProductName = "Produto B",
                            Quantity = 1,
                            UnitPrice = 50.50m
                        }
                    }
                },
                new Order
                {
                    CustomerId = "customer-002",
                    CustomerName = "Maria Santos",
                    OrderDate = DateTime.UtcNow.AddDays(-1),
                    Status = "Pending",
                    TotalAmount = 75.25m,
                    UpdatedAt = DateTime.UtcNow,
                    Items = new List<OrderItem>
                    {
                        new OrderItem
                        {
                            ProductId = 3,
                            ProductName = "Produto C",
                            Quantity = 3,
                            UnitPrice = 25.08m
                        }
                    }
                }
            };

            context.Orders.AddRange(orders);
            context.SaveChanges();
        }
    }
}
