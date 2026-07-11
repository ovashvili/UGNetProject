using OrdersApi.Models.Entities;

namespace OrdersApi.Services
{
    public interface ITokenService
    {
        string GenerateToken(ApplicationUser user, IList<string> roles);
    }
}
