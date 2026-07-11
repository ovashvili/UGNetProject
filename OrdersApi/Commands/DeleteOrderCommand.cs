using MediatR;

namespace OrdersApi.Commands;

public class DeleteOrderCommand : IRequest<bool>
{
    public Guid Id { get; set; }
}
