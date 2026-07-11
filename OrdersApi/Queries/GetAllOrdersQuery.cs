using MediatR;
using OrdersApi.Dtos;

namespace OrdersApi.Queries;

public class GetAllOrdersQuery : IRequest<IEnumerable<OrderDTO>> { }
