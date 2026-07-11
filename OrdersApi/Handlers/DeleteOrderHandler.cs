using MediatR;
using Microsoft.Extensions.Logging;
using OrdersApi.Commands;
using OrdersApi.Events;
using OrdersApi.Messaging;
using OrdersApi.Repositories;
using System.Text.Json;

namespace OrdersApi.Handlers;

public class DeleteOrderHandler
    : IRequestHandler<DeleteOrderCommand, bool>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<DeleteOrderHandler> _logger;

    public DeleteOrderHandler(
        IOrderRepository orderRepository,
        IMessagePublisher messagePublisher,
        ILogger<DeleteOrderHandler> logger)
    {
        _orderRepository = orderRepository;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task<bool> Handle(
        DeleteOrderCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _orderRepository.DeleteAsync(request.Id);

        if (result)
        {
            try
            {
                var orderDeletedEvent = new OrderDeletedEvent
                {
                    OrderId = request.Id,
                    OccurredAt = DateTime.UtcNow
                };

                var serializedEvent = JsonSerializer.Serialize(orderDeletedEvent);
                await _messagePublisher.PublishAsync("DeleteOrdersTopic", serializedEvent);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to publish OrderDeletedEvent for Order {OrderId}", request.Id);
            }
        }

        return result;
    }
}
