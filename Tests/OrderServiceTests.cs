using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using SalesService.Infrastructure;
using SalesService.Services;
using Shared.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;
using System.Net.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Tests
{
    // Testes unitários para o OrderService
    public class OrderServiceTests
    {
        private readonly OrderService _orderService;
        private readonly Mock<ILogger<OrderService>> _loggerMock;
        private readonly Mock<IHttpClientFactory> _httpClientFactoryMock;
        private readonly Mock<IRabbitMQPublisher> _rabbitMQPublisherMock;

        // Construtor que configura o ambiente de teste
        public OrderServiceTests()
        {
            var options = new DbContextOptionsBuilder<SalesDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase") // Usa banco em memória para testes
                .Options;

            var context = new SalesDbContext(options);
            _loggerMock = new Mock<ILogger<OrderService>>();
            _httpClientFactoryMock = new Mock<IHttpClientFactory>();
            _rabbitMQPublisherMock = new Mock<IRabbitMQPublisher>();
            
            _orderService = new OrderService(
                context, 
                _httpClientFactoryMock.Object, 
                _rabbitMQPublisherMock.Object, 
                _loggerMock.Object);
        }

        // Teste para verificar se GetAllOrders retorna todos os pedidos
        [Fact]
        public async Task GetAllOrders_ShouldReturnAllOrders()
        {
            // Arrange - Prepara os dados de teste
            var order1 = new CreateOrderDto { CustomerId = "1", CustomerName = "Customer 1", Items = new List<CreateOrderItemDto>() };
            var order2 = new CreateOrderDto { CustomerId = "2", CustomerName = "Customer 2", Items = new List<CreateOrderItemDto>() };

            await _orderService.CreateOrderAsync(order1);
            await _orderService.CreateOrderAsync(order2);

            // Act - Executa a ação a ser testada
            var result = await _orderService.GetAllOrdersAsync();

            // Assert - Verifica se o resultado é o esperado
            Assert.Equal(2, result.Count);
        }
    }
}
