using InventoryService.Domain;
using InventoryService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Shared.DTOs;

namespace InventoryService.Services
{
    public class ProductService
    {
        private readonly InventoryDbContext _context;
        private readonly ILogger<ProductService> _logger;

        public ProductService(InventoryDbContext context, ILogger<ProductService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ProductDto>> GetAllProductsAsync()
        {
            _logger.LogInformation("Buscando todos os produtos");
            
            var products = await _context.Products
                .Where(p => p.StockQuantity > 0)
                .OrderBy(p => p.Name)
                .ToListAsync();

            return products.Select(p => MapToDto(p)).ToList();
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            _logger.LogInformation("Buscando produto com ID: {ProductId}", id);
            
            var product = await _context.Products.FindAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning("Produto com ID {ProductId} não encontrado", id);
                return null;
            }

            return MapToDto(product);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createDto)
        {
            _logger.LogInformation("Criando novo produto: {ProductName}", createDto.Name);

            if (createDto.StockQuantity < 0)
                throw new ArgumentException("A quantidade em estoque não pode ser negativa");

            if (createDto.Price <= 0)
                throw new ArgumentException("O preço deve ser maior que zero");

            var product = new Product
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                StockQuantity = createDto.StockQuantity,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Produto criado com sucesso: {ProductName} (ID: {ProductId})", 
                product.Name, product.Id);

            return MapToDto(product);
        }

        public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductDto updateDto)
        {
            _logger.LogInformation("Atualizando produto com ID: {ProductId}", id);

            var product = await _context.Products.FindAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning("Produto com ID {ProductId} não encontrado para atualização", id);
                return null;
            }

            if (updateDto.StockQuantity < 0)
                throw new ArgumentException("A quantidade em estoque não pode ser negativa");

            if (updateDto.Price <= 0)
                throw new ArgumentException("O preço deve ser maior que zero");

            product.Name = updateDto.Name;
            product.Description = updateDto.Description;
            product.Price = updateDto.Price;
            product.StockQuantity = updateDto.StockQuantity;
            product.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Produto atualizado com sucesso: {ProductName} (ID: {ProductId})", 
                product.Name, product.Id);

            return MapToDto(product);
        }

        public async Task<bool> DeleteProductAsync(int id)
        {
            _logger.LogInformation("Excluindo produto com ID: {ProductId}", id);

            var product = await _context.Products.FindAsync(id);
            
            if (product == null)
            {
                _logger.LogWarning("Produto com ID {ProductId} não encontrado para exclusão", id);
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Produto excluído com sucesso: {ProductName} (ID: {ProductId})", 
                product.Name, product.Id);

            return true;
        }

        public async Task<bool> CheckStockAsync(int productId, int quantity)
        {
            _logger.LogInformation("Verificando estoque para produto ID: {ProductId}, quantidade: {Quantity}", 
                productId, quantity);

            var product = await _context.Products.FindAsync(productId);
            
            if (product == null)
            {
                _logger.LogWarning("Produto com ID {ProductId} não encontrado para verificação de estoque", productId);
                return false;
            }

            return product.HasSufficientStock(quantity);
        }

        public async Task<bool> ReduceStockAsync(int productId, int quantity)
        {
            _logger.LogInformation("Reduzindo estoque do produto ID: {ProductId}, quantidade: {Quantity}", 
                productId, quantity);

            var product = await _context.Products.FindAsync(productId);
            
            if (product == null)
            {
                _logger.LogWarning("Produto com ID {ProductId} não encontrado para redução de estoque", productId);
                return false;
            }

            var success = product.ReduceStock(quantity);
            
            if (success)
            {
                await _context.SaveChangesAsync();
                _logger.LogInformation("Estoque reduzido com sucesso para produto ID: {ProductId}", productId);
            }
            else
            {
                _logger.LogWarning("Estoque insuficiente para produto ID: {ProductId}", productId);
            }

            return success;
        }

        private ProductDto MapToDto(Product product)
        {
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                StockQuantity = product.StockQuantity
            };
        }
    }
}
