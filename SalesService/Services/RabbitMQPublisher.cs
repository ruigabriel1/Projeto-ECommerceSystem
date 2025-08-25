using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using Shared.Events;
using System.Text;
using System.Text.Json;

namespace SalesService.Services
{
    // Serviço responsável por publicar eventos no RabbitMQ
    public class RabbitMQPublisher : IRabbitMQPublisher
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly ILogger<RabbitMQPublisher> _logger;
        private readonly string _exchangeName;
        private readonly string _routingKey;

        // Construtor do publicador RabbitMQ
        public RabbitMQPublisher(
            ILogger<RabbitMQPublisher> logger,
            string hostName = "localhost",
            string userName = "guest",
            string password = "guest",
            string exchangeName = "ecommerce_exchange",
            string routingKey = "sale.confirmed")
        {
            _logger = logger;
            _exchangeName = exchangeName;
            _routingKey = routingKey;

            try
            {
                var factory = new ConnectionFactory
                {
                    HostName = hostName,
                    UserName = userName,
                    Password = password
                };

                _connection = factory.CreateConnection();
                _channel = _connection.CreateModel();

                _channel.ExchangeDeclare(
                    exchange: _exchangeName,
                    type: ExchangeType.Direct,
                    durable: true,
                    autoDelete: false);

                _logger.LogInformation("Publicador RabbitMQ configurado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao configurar publicador RabbitMQ");
                throw;
            }
        }

        // Publica um evento de venda confirmada
        public void PublishSaleConfirmedEvent(SaleConfirmedEvent saleEvent)
        {
            try
            {
                var message = JsonSerializer.Serialize(saleEvent);
                var body = Encoding.UTF8.GetBytes(message);

                _channel.BasicPublish(
                    exchange: _exchangeName,
                    routingKey: _routingKey,
                    basicProperties: null,
                    body: body);

                _logger.LogInformation(
                    "Evento de venda confirmada publicado: OrderId {OrderId}, EventId {EventId}",
                    saleEvent.OrderId, saleEvent.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao publicar evento de venda confirmada: OrderId {OrderId}", saleEvent.OrderId);
                throw;
            }
        }

        // Libera recursos do RabbitMQ
        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
