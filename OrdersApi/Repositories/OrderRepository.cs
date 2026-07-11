using Microsoft.EntityFrameworkCore;
using OrdersApi.Db;
using OrdersApi.Models.Entities;

namespace OrdersApi.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
        await _context.SaveChangesAsync();
    }

    public async Task<Order?> UpdateAsync(Order order)
    {
        var existingOrder = await _context.Orders.FindAsync(order.Id);

        if (existingOrder == null)
            return null;

        _context.Entry(existingOrder).CurrentValues.SetValues(order);

        await _context.SaveChangesAsync();

        return existingOrder;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task<Order?> GetByIdAsync(Guid id)
    {
        return await _context.Orders.FindAsync(id);
    }

    public async Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders.ToListAsync();
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var order = await _context.Orders.FindAsync(id);

        if (order == null)
            return false;

        _context.Orders.Remove(order);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<IEnumerable<Order>> SearchAsync(string? product, int? customerId)
    {
        var query = _context.Orders.AsQueryable();

        if (!string.IsNullOrEmpty(product))
        {
            query = query.Where(o => o.Product.ToLower().Contains(product.ToLower()));
        }

        if (customerId.HasValue)
        {
            query = query.Where(o => o.CustomerId == customerId.Value);
        }

        return await query.ToListAsync();
    }
}
