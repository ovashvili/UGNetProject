using MediatR;
using OrdersApi.Dtos;
using OrdersApi.Queries;
using OrdersApi.Repositories;

namespace OrdersApi.Handlers;

public class SearchOrdersHandler : IRequestHandler<SearchOrdersQuery, IEnumerable<OrderDTO>>
{
    private readonly IOrderRepository _repository;

    public SearchOrdersHandler(IOrderRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<OrderDTO>> Handle(SearchOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _repository.SearchAsync(request.Product, request.CustomerId);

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
