using OrdersApi.Models.Entities;

namespace OrdersApi.Repositories;

public interface IOrderRepository
{
    Task AddAsync(Order order);
    Task<Order?> UpdateAsync(Order order);
    Task SaveChangesAsync();

    Task<Order?> GetByIdAsync(Guid id);
    Task<IEnumerable<Order>> GetAllAsync();
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<Order>> SearchAsync(string? product, int? customerId);
}
