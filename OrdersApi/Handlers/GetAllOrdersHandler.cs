using MediatR;
using OrdersApi.Dtos;
using OrdersApi.Queries;
using OrdersApi.Repositories;

namespace OrdersApi.Handlers;

public class GetAllOrdersHandler : IRequestHandler<GetAllOrdersQuery, IEnumerable<OrderDTO>>
{
    private readonly IOrderRepository _repository;

    public GetAllOrdersHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<OrderDTO>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.GetAllAsync();

        return orders.Select(order => new OrderDTO
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Product = order.Product,
            Quantity = order.Quantity,
            Price = order.Price,
            CreatedAt = order.CreatedAt
        });
    }
}
