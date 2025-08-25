using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SalesService.Domain
{
    /// <summary>
    /// Entidade que representa um pedido no sistema de vendas
    /// </summary>
    [Table("Orders")]
    public class Order
    {
        /// <summary>
        /// ID único do pedido (chave primária)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// ID do cliente
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string CustomerId { get; set; } = string.Empty;

        /// <summary>
        /// Nome do cliente
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string CustomerName { get; set; } = string.Empty;

        /// <summary>
        /// Data de criação do pedido
        /// </summary>
        [Required]
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Status do pedido
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = "Pendente";

        /// <summary>
        /// Valor total do pedido
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Itens do pedido
        /// </summary>
        public virtual ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        /// <summary>
        /// Data da última atualização do pedido
        /// </summary>
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Entidade que representa um item de pedido
    /// </summary>
    [Table("OrderItems")]
    public class OrderItem
    {
        /// <summary>
        /// ID único do item (chave primária)
        /// </summary>
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        /// <summary>
        /// ID do pedido (chave estrangeira)
        /// </summary>
        [Required]
        public int OrderId { get; set; }

        /// <summary>
        /// Pedido relacionado
        /// </summary>
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; } = null!;

        /// <summary>
        /// ID do produto
        /// </summary>
        [Required]
        public int ProductId { get; set; }

        /// <summary>
        /// Nome do produto
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string ProductName { get; set; } = string.Empty;

        /// <summary>
        /// Quantidade do produto
        /// </summary>
        [Required]
        public int Quantity { get; set; }

        /// <summary>
        /// Preço unitário do produto
        /// </summary>
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        /// <summary>
        /// Preço total do item (quantidade * preço unitário)
        /// </summary>
        [NotMapped]
        public decimal TotalPrice => Quantity * UnitPrice;
    }
}
