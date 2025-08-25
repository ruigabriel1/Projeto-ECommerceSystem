using Microsoft.EntityFrameworkCore;
using SalesService.Domain;
using SalesService.Infrastructure;
using Shared.DTOs;
using Shared.Events;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace SalesService.Services
{
    public class OrderService
    {
        private readonly SalesDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IRabbitMQPublisher _rabbitMQPublisher;
        private readonly ILogger<OrderService> _logger;

        // Construtor do serviço de pedidos
        public OrderService(
            SalesDbContext context,
            IHttpClientFactory httpClientFactory,
            IRabbitMQPublisher rabbitMQPublisher,
            ILogger<OrderService> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _rabbitMQPublisher = rabbitMQPublisher;
            _logger = logger;
        }

        // Obtém todos os pedidos cadastrados
        public async Task<List<OrderDto>> GetAllOrdersAsync()
        {
            _logger.LogInformation("Buscando todos os pedidos");
            
            var orders = await _context.Orders
                .Include(o => o.Items)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            return orders.Select(MapToDto).ToList();
        }

        // Obtém um pedido específico pelo ID
        public async Task<OrderDto?> GetOrderByIdAsync(int id)
        {
            _logger.LogInformation("Buscando pedido com ID: {OrderId}", id);
            
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);
            
            if (order == null)
            {
                _logger.LogWarning("Pedido com ID {OrderId} não encontrado", id);
                return null;
            }

            return MapToDto(order);
        }

        // Cria um novo pedido
        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createDto)
        {
            _logger.LogInformation("Criando novo pedido para o cliente: {CustomerName}", createDto.CustomerName);

            await ValidateStockAsync(createDto.Items);

            var order = new Order
            {
                CustomerId = createDto.CustomerId,
                CustomerName = createDto.CustomerName,
                OrderDate = DateTime.UtcNow,
                Status = "Pendente",
                TotalAmount = 0,
                Items = new List<OrderItem>()
            };

            foreach (var itemDto in createDto.Items)
            {
                var productInfo = await GetProductInfoAsync(itemDto.ProductId);
                
                if (productInfo == null)
                {
                    throw new ArgumentException($"Produto com ID {itemDto.ProductId} não encontrado");
                }

                var orderItem = new OrderItem
                {
                    ProductId = itemDto.ProductId,
                    ProductName = productInfo.Name,
                    Quantity = itemDto.Quantity,
                    UnitPrice = productInfo.Price
                };

                order.Items.Add(orderItem);
                order.TotalAmount += orderItem.TotalPrice;
            }

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Pedido criado com sucesso: ID {OrderId}, Total: {TotalAmount}", 
                order.Id, order.TotalAmount);

            await PublishSaleConfirmedEventAsync(order);

            return MapToDto(order);
        }

        // Valida se há estoque suficiente para os itens do pedido
        private async Task ValidateStockAsync(List<CreateOrderItemDto> items)
        {
            using var httpClient = _httpClientFactory.CreateClient("InventoryService");

            foreach (var item in items)
            {
                var response = await httpClient.GetAsync($"/api/products/{item.ProductId}/stock?quantity={item.Quantity}");
                
                if (!response.IsSuccessStatusCode)
                {
                    throw new InvalidOperationException($"Estoque insuficiente para o produto com ID {item.ProductId}");
                }

                var hasStock = await response.Content.ReadFromJsonAsync<bool>();
                
                if (!hasStock)
                {
                    throw new InvalidOperationException($"Estoque insuficiente para o produto com ID {item.ProductId}");
                }
            }
        }

        // Obtém informações do produto
        private async Task<ProductInfo?> GetProductInfoAsync(int productId)
        {
            using var httpClient = _httpClientFactory.CreateClient("InventoryService");

            try
            {
                var response = await httpClient.GetAsync($"/api/products/{productId}");
                
                if (!response.IsSuccessStatusCode)
                {
                    return null;
                }

                var productDto = await response.Content.ReadFromJsonAsync<ProductDto>();
                
                return new ProductInfo
                {
                    Id = productDto!.Id,
                    Name = productDto.Name,
                    Price = productDto.Price
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter informações do produto ID {ProductId}", productId);
                return null;
            }
        }

        // Publica evento de venda confirmada
        private async Task PublishSaleConfirmedEventAsync(Order order)
        {
            try
            {
                var saleEvent = new SaleConfirmedEvent
                {
                    OrderId = order.Id,
                    Items = order.Items.Select(i => new SaleItem
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList()
                };

                _rabbitMQPublisher.PublishSaleConfirmedEvent(saleEvent);
                
                order.Status = "Confirmado";
                await _context.SaveChangesAsync();

                _logger.LogInformation("Evento de venda confirmada publicado para o pedido ID {OrderId}", order.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao publicar evento de venda confirmada para o pedido ID {OrderId}", order.Id);
                order.Status = "Erro no processamento";
                await _context.SaveChangesAsync();
                throw;
            }
        }

        // Mapeia um pedido para o DTO
        private OrderDto MapToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                CustomerName = order.CustomerName,
                OrderDate = order.OrderDate,
                Status = order.Status,
                TotalAmount = order.TotalAmount,
                Items = order.Items.Select(i => new OrderItemDto
                {
                    ProductId = i.ProductId,
                    ProductName = i.ProductName,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };
        }

        // Classe interna para informações do produto
        private class ProductInfo
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public decimal Price { get; set; }
        }
    }
}
