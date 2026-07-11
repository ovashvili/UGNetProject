using MediatR;
using OrdersApi.Dtos;
using OrdersApi.Queries;
using OrdersApi.Repositories;

namespace OrdersApi.Handlers;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderDTO?>
{
    private readonly IOrderRepository _repository;

    public GetOrderByIdHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<OrderDTO?> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
        {
            return null;
        }

        var order = await _repository.GetByIdAsync(request.Id);

        if (order is null)
        {
            return null;
        }

        return new OrderDTO
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Product = order.Product,
            Quantity = order.Quantity,
            Price = order.Price,
            CreatedAt = order.CreatedAt
        };
    }
}
