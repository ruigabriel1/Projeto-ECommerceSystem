using System;
using System.Collections.Generic;

namespace Shared.Events
{
    // Evento publicado quando uma venda é confirmada
    public class SaleConfirmedEvent
    {
        public Guid EventId { get; set; } = Guid.NewGuid(); // Identificador único do evento
        public int OrderId { get; set; } // ID do pedido confirmado
        public DateTime ConfirmationDate { get; set; } = DateTime.UtcNow; // Data de confirmação da venda
        public List<SaleItem> Items { get; set; } = new List<SaleItem>(); // Lista de itens vendidos

        public SaleConfirmedEvent() { }

        // Construtor para criar evento com dados específicos
        public SaleConfirmedEvent(int orderId, List<SaleItem> items)
        {
            OrderId = orderId;
            Items = items;
        }
    }

    // Representa um item vendido no evento
    public class SaleItem
    {
        public int ProductId { get; set; } // ID do produto vendido
        public int Quantity { get; set; } // Quantidade vendida

        public SaleItem() { }

        // Construtor para criar item com dados específicos
        public SaleItem(int productId, int quantity)
        {
            ProductId = productId;
            Quantity = quantity;
        }
    }
}
