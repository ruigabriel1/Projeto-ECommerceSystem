using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InventoryService.Domain
{
    /// <summary>
    /// Entidade que representa um produto no sistema de inventário
    /// </summary>
    [Table("Products")]
    public class Product
    {
        /// <summary>
        /// ID único do produto (chave primária)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// Nome do produto
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Descrição detalhada do produto
        /// </summary>
        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        /// <summary>
        /// Preço do produto
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        /// <summary>
        /// Quantidade disponível em estoque
        /// </summary>
        [Required]
        public int StockQuantity { get; set; }

        /// <summary>
        /// Data de criação do produto
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Data da última atualização do produto
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Método para reduzir o estoque do produto
        /// </summary>
        /// <param name="quantity">Quantidade a ser reduzida</param>
        /// <returns>True se a operação foi bem-sucedida, False se não há estoque suficiente</returns>
        public bool ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero", nameof(quantity));

            if (StockQuantity < quantity)
                return false;

            StockQuantity -= quantity;
            UpdatedAt = DateTime.UtcNow;
            return true;
        }

        /// <summary>
        /// Método para aumentar o estoque do produto
        /// </summary>
        /// <param name="quantity">Quantidade a ser aumentada</param>
        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("A quantidade deve ser maior que zero", nameof(quantity));

            StockQuantity += quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        /// <summary>
        /// Método para verificar se há estoque suficiente
        /// </summary>
        /// <param name="quantity">Quantidade necessária</param>
        /// <returns>True se há estoque suficiente, False caso contrário</returns>
        public bool HasSufficientStock(int quantity)
        {
            return StockQuantity >= quantity;
        }
    }
}
