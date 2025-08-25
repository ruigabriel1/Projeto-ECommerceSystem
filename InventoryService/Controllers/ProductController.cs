using InventoryService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.DTOs;

namespace InventoryService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly ILogger<ProductsController> _logger;

        #region Construtor
        public ProductsController(ProductService productService, ILogger<ProductsController> logger)
        {
            _productService = productService;
            _logger = logger;
        }
        #endregion

        #region Operações CRUD
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts()
        {
            try
            {
                var products = await _productService.GetAllProductsAsync();
                return Ok(products);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter produtos");
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            try
            {
                var product = await _productService.GetProductByIdAsync(id);
                
                if (product == null)
                {
                    return NotFound();
                }

                return Ok(product);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter produto com ID {ProductId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createDto)
        {
            try
            {
                var product = await _productService.CreateProductAsync(createDto);
                return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para criação de produto");
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar produto");
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductDto updateDto)
        {
            try
            {
                var product = await _productService.UpdateProductAsync(id, updateDto);
                
                if (product == null)
                {
                    return NotFound();
                }

                return Ok(product);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Dados inválidos para atualização do produto ID {ProductId}", id);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao atualizar produto com ID {ProductId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                var result = await _productService.DeleteProductAsync(id);
                
                if (!result)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao excluir produto com ID {ProductId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }
        #endregion

        #region Operações de Estoque
        [HttpGet("{id}/stock")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> CheckStock(int id, [FromQuery] int quantity)
        {
            try
            {
                var hasStock = await _productService.CheckStockAsync(id, quantity);
                return Ok(hasStock);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao verificar estoque do produto ID {ProductId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }

        [HttpPost("{id}/reduce-stock")]
        [AllowAnonymous]
        public async Task<ActionResult<bool>> ReduceStock(int id, [FromQuery] int quantity)
        {
            try
            {
                var success = await _productService.ReduceStockAsync(id, quantity);
                return Ok(success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao reduzir estoque do produto ID {ProductId}", id);
                return StatusCode(500, "Erro interno do servidor");
            }
        }
        #endregion
    }
}
