using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrdersApi.Commands;

namespace OrdersApi.Pages.Orders;

[Authorize(Roles = "Admin")]
public class CreateModel : PageModel
{
    private readonly IMediator _mediator;

    public CreateModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    [BindProperty]
    public OrderInputModel Order { get; set; } = new();

    [TempData]
    public string? ErrorMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var command = new CreateOrderCommand
            {
                CustomerId = Order.CustomerId,
                Product = Order.Product,
                Quantity = Order.Quantity,
                Price = Order.Price
            };

            await _mediator.Send(command);

            return RedirectToPage("./Index");
        }
        catch (Exception)
        {
            ErrorMessage = "An unexpected error occurred while creating the order. Please try again.";
            return Page();
        }
    }

    public class OrderInputModel
    {
        public int CustomerId { get; set; }

        public string Product { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }
    }
}
