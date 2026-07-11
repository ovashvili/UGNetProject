using MediatR;

namespace OrdersApi.Commands;
public class CreateOrderCommand : IRequest<Guid>
{
    public int CustomerId { get; set; }

    public string Product { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal Price { get; set; }
}
