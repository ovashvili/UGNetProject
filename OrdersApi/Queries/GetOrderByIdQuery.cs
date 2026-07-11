using MediatR;
using OrdersApi.Dtos;

namespace OrdersApi.Queries;

public class GetOrderByIdQuery : IRequest<OrderDTO?>
{
    public Guid Id { get; set; }
}
