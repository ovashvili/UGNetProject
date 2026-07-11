using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrdersApi.Commands;
using OrdersApi.Dtos;
using OrdersApi.Queries;

namespace OrdersApi.Pages.Orders;

[Authorize(Roles = "Admin")]
public class EditModel : PageModel
{
    private readonly IMediator _mediator;

    public EditModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public OrderEditInputModel Order { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        if (id == Guid.Empty)
        {
            return NotFound();
        }

        var order = await _mediator.Send(new GetOrderByIdQuery { Id = id });

        if (order == null)
        {
            return NotFound();
        }

        Order = new OrderEditInputModel
        {
            Id = order.Id,
            CustomerId = order.CustomerId,
            Product = order.Product,
            Quantity = order.Quantity,
            Price = order.Price
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var command = new UpdateOrderCommand
        {
            Id = Order.Id,
            CustomerId = Order.CustomerId,
            Product = Order.Product,
            Quantity = Order.Quantity,
            Price = Order.Price
        };

        var result = await _mediator.Send(command);

        if (result == null)
        {
            return NotFound();
        }

        return RedirectToPage("./Index");
    }

    public class OrderEditInputModel
    {
        public Guid Id { get; set; }

        public int CustomerId { get; set; }

        public string Product { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
