using MediatR;
using Microsoft.Extensions.Logging;
using OrdersApi.Commands;
using OrdersApi.Events;
using OrdersApi.Messaging;
using OrdersApi.Models.Entities;
using OrdersApi.Repositories;
using System.Text.Json;

namespace OrdersApi.Handlers;
public class UpdateOrderHandler
    : IRequestHandler<UpdateOrderCommand, Order?>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<UpdateOrderHandler> _logger;

    public UpdateOrderHandler(
        IOrderRepository orderRepository,
        IMessagePublisher messagePublisher,
        ILogger<UpdateOrderHandler> logger)
    {
        _orderRepository = orderRepository;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task<Order?> Handle(
        UpdateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = new Order
        {
            Id = request.Id,
            CustomerId = request.CustomerId,
            Product = request.Product,
            Quantity = request.Quantity,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow
        };

        await _orderRepository.UpdateAsync(order);

        var orderUpdatedEvent = new OrderUpdatedEvent
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            Product = order.Product,
            Quantity = order.Quantity,
            Price = order.Price,
            OccurredAt = DateTime.UtcNow
        };

        var serializedOrderEvent = JsonSerializer.Serialize(orderUpdatedEvent);

        try
        {
            await _messagePublisher.PublishAsync("UpdateOrdersTopic", serializedOrderEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish OrderUpdatedEvent for Order {OrderId}", order.Id);
        }

        return order;
    }
}
