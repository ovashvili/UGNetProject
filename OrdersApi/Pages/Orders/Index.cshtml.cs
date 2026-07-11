using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using OrdersApi.Dtos;
using OrdersApi.Queries;

namespace OrdersApi.Pages.Orders;

[Authorize(Roles = "Admin,Reader")]
public class IndexModel : PageModel
{
    private readonly IMediator _mediator;

    public IndexModel(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IEnumerable<OrderDTO> Orders { get; set; } = Enumerable.Empty<OrderDTO>();

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        try
        {
            var result = await _mediator.Send(new GetAllOrdersQuery());
            Orders = result.OrderByDescending(o => o.CreatedAt);
        }
        catch (Exception)
        {
            ErrorMessage = "Unable to load orders. Please try again later.";
        }
    }
}
