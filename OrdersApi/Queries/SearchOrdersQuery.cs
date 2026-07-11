using MediatR;
using OrdersApi.Dtos;

namespace OrdersApi.Queries;

public class SearchOrdersQuery : IRequest<IEnumerable<OrderDTO>>
{
    public string? Product { get; set; }
    public int? CustomerId { get; set; }
}
