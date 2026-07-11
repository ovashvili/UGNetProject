using MediatR;
using OrdersApi.Models.Entities;

namespace OrdersApi.Commands;

public class UpdateOrderCommand : IRequest<Order>
{
    public Guid Id { get; set; }
    public int CustomerId { get; set; }

    public string Product { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal Price { get; set; }
}
