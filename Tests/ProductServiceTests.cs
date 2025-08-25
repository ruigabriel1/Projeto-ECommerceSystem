using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using InventoryService.Infrastructure;
using InventoryService.Services;
using Shared.DTOs;
using System.Threading.Tasks;
using Xunit;

namespace Tests
{
    // Testes unitários para o ProductService
    public class ProductServiceTests
    {
        private readonly ProductService _productService;
        private readonly Mock<ILogger<ProductService>> _loggerMock;

        // Construtor que configura o ambiente de teste
        public ProductServiceTests()
        {
            var options = new DbContextOptionsBuilder<InventoryDbContext>()
                .UseInMemoryDatabase(databaseName: "TestDatabase") // Usa banco em memória para testes
                .Options;

            var context = new InventoryDbContext(options);
            _loggerMock = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(context, _loggerMock.Object);
        }

        // Teste para verificar se GetAllProducts retorna todos os produtos
        [Fact]
        public async Task GetAllProducts_ShouldReturnAllProducts()
        {
            // Arrange - Prepara os dados de teste
            var product1 = new CreateProductDto { Name = "Product 1", Description = "Description 1", Price = 10.0m, StockQuantity = 100 };
            var product2 = new CreateProductDto { Name = "Product 2", Description = "Description 2", Price = 20.0m, StockQuantity = 200 };

            await _productService.CreateProductAsync(product1);
            await _productService.CreateProductAsync(product2);

            // Act - Executa a ação a ser testada
            var result = await _productService.GetAllProductsAsync();

            // Assert - Verifica se o resultado é o esperado
            Assert.Equal(2, result.Count);
        }
    }
}
