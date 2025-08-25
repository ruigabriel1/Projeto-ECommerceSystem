using Shared.Events;

namespace SalesService.Services
{
    // Interface para o publicador RabbitMQ
    public interface IRabbitMQPublisher
    {
        // Publica um evento de venda confirmada
        void PublishSaleConfirmedEvent(SaleConfirmedEvent saleEvent);
    }
}
