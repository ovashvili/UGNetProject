using MediatR;
using Microsoft.Extensions.Logging;
using OrdersApi.Commands;
using OrdersApi.Events;
using OrdersApi.Messaging;
using OrdersApi.Models.Entities;
using OrdersApi.Repositories;
using System.Text.Json;

namespace OrdersApi.Handlers;

public class CreateOrderHandler
    : IRequestHandler<CreateOrderCommand, Guid>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IMessagePublisher _messagePublisher;
    private readonly ILogger<CreateOrderHandler> _logger;

    public CreateOrderHandler(
        IOrderRepository orderRepository,
        IMessagePublisher messagePublisher,
        ILogger<CreateOrderHandler> logger)
    {
        _orderRepository = orderRepository;
        _messagePublisher = messagePublisher;
        _logger = logger;
    }

    public async Task<Guid> Handle(
        CreateOrderCommand request,
        CancellationToken cancellationToken)
    {
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = request.CustomerId,
            Product = request.Product,
            Quantity = request.Quantity,
            Price = request.Price,
            CreatedAt = DateTime.UtcNow
        };

        await _orderRepository.AddAsync(order);

        var orderCreatedEvent = new OrderCreatedEvent
        {
            OrderId = order.Id,
            CustomerId = order.CustomerId,
            Product = order.Product,
            Quantity = order.Quantity,
            Price = order.Price,
            OccurredAt = DateTime.UtcNow
        };

        var serializedOrderEvent = JsonSerializer.Serialize(orderCreatedEvent);

        try
        {
            await _messagePublisher.PublishAsync("CreateOrdersTopic", serializedOrderEvent);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish OrderCreatedEvent for OrderId {OrderId}", order.Id);
        }

        return order.Id;
    }
}
