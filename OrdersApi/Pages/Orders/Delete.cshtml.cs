using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrdersApi.Commands;
using OrdersApi.Dtos;
using OrdersApi.Queries;

namespace OrdersApi.Pages.Orders;

[Authorize(Roles = "Admin")]
public class DeleteModel : PageModel
{
    private readonly IMediator _mediator;

    public DeleteModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public OrderDTO Order { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(Guid id)
    {
        var order = await _mediator.Send(new GetOrderByIdQuery { Id = id });

        if (order == null)
        {
            return NotFound();
        }

        Order = order;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(Guid id)
    {
        var result = await _mediator.Send(new DeleteOrderCommand { Id = id });

        if (!result)
        {
            return NotFound();
        }

        return RedirectToPage("/Orders/Index");
    }
}
