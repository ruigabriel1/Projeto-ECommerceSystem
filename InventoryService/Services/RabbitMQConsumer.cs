using InventoryService.Domain;
using InventoryService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.Events;
using System.Text;
using System.Text.Json;

namespace InventoryService.Services
{
    // Serviço responsável por consumir eventos do RabbitMQ
    public class RabbitMQConsumer : IHostedService
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<RabbitMQConsumer> _logger;

        // Construtor do consumidor RabbitMQ
        public RabbitMQConsumer(
            IServiceProvider serviceProvider,
            ILogger<RabbitMQConsumer> logger,
            string hostName = "localhost",
            string userName = "guest",
            string password = "guest",
            string exchangeName = "ecommerce_exchange",
            string queueName = "inventory_queue",
            string routingKey = "sale.confirmed")
        {
            _serviceProvider = serviceProvider;
            _logger = logger;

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

                // Declara exchange para receber mensagens
                _channel.ExchangeDeclare(
                    exchange: exchangeName,
                    type: ExchangeType.Direct,
                    durable: true,
                    autoDelete: false);

                // Declara fila para processamento
                _channel.QueueDeclare(
                    queue: queueName,
                    durable: true,
                    exclusive: false,
                    autoDelete: false,
                    arguments: null);

                // Associa fila ao exchange
                _channel.QueueBind(
                    queue: queueName,
                    exchange: exchangeName,
                    routingKey: routingKey);

                _logger.LogInformation("Consumidor RabbitMQ configurado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao configurar consumidor RabbitMQ");
                throw;
            }
        }

        // Inicia o consumo de mensagens
        public void StartConsuming()
        {
            try
            {
                var consumer = new EventingBasicConsumer(_channel);
                consumer.Received += async (model, ea) =>
                {
                    try
                    {
                        var body = ea.Body.ToArray();
                        var message = Encoding.UTF8.GetString(body);
                        _logger.LogInformation("Mensagem recebida: {Message}", message);

                        await ProcessMessage(message);

                        _channel.BasicAck(ea.DeliveryTag, false);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Erro ao processar mensagem RabbitMQ");
                        _channel.BasicNack(ea.DeliveryTag, false, true);
                    }
                };

                _channel.BasicConsume(
                    queue: "inventory_queue",
                    autoAck: false,
                    consumer: consumer);

                _logger.LogInformation("Consumidor RabbitMQ iniciado com sucesso");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao iniciar consumidor RabbitMQ");
                throw;
            }
        }

        // Processa mensagem recebida do RabbitMQ
        private async Task ProcessMessage(string message)
        {
            try
            {
                var saleEvent = JsonSerializer.Deserialize<SaleConfirmedEvent>(message);
                
                if (saleEvent == null)
                {
                    _logger.LogWarning("Mensagem inválida recebida: {Message}", message);
                    return;
                }

                _logger.LogInformation("Processando evento de venda confirmada: OrderId {OrderId}", saleEvent.OrderId);

                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<InventoryDbContext>();

                // Reduz estoque para cada item da venda
                foreach (var item in saleEvent.Items)
                {
                    var product = await dbContext.Products.FindAsync(item.ProductId);
                    
                    if (product == null)
                    {
                        _logger.LogWarning("Produto não encontrado: ProductId {ProductId}", item.ProductId);
                        continue;
                    }

                    var success = product.ReduceStock(item.Quantity);
                    
                    if (success)
                    {
                        _logger.LogInformation(
                            "Estoque reduzido: ProductId {ProductId}, Quantidade {Quantity}, Novo estoque: {StockQuantity}",
                            item.ProductId, item.Quantity, product.StockQuantity);
                    }
                    else
                    {
                        _logger.LogWarning(
                            "Estoque insuficiente: ProductId {ProductId}, Quantidade solicitada {Quantity}, Estoque atual {StockQuantity}",
                            item.ProductId, item.Quantity, product.StockQuantity);
                    }
                }

                await dbContext.SaveChangesAsync();
                _logger.LogInformation("Evento processado com sucesso: OrderId {OrderId}", saleEvent.OrderId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao processar mensagem: {Message}", message);
                throw;
            }
        }

        // Inicia o serviço de consumo
        public Task StartAsync(CancellationToken cancellationToken)
        {
            StartConsuming();
            return Task.CompletedTask;
        }

        // Para o serviço de consumo
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _channel?.Close();
            _connection?.Close();
            return Task.CompletedTask;
        }

        // Libera recursos do RabbitMQ
        public void Dispose()
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
    }
}
