using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace OrdersApi.Pages.Account;

[Authorize]
public class AccessDeniedModel : PageModel
{
    public void OnGet()
    {
    }
}
