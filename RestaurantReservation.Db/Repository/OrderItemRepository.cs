using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class OrderItemRepository(RestaurantReservationContext context): IService<OrderItem>
{
  private RestaurantReservationContext _context = context;


public async Task CreateAsync(OrderItem entity)
  {
    _context.OrderItems.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<OrderItem?> GetByIdAsync(Guid id)
  {
    return await _context.OrderItems.FindAsync(id);
  }

  public async Task<IEnumerable<OrderItem>> GetAllAsync()
  {
    return await _context.OrderItems.ToListAsync();
  }

  public async Task UpdateAsync(OrderItem entity)
  {
    _context.OrderItems.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var orderItem = await _context.OrderItems.FindAsync(id);
    if (orderItem != null)
    {
      _context.OrderItems.Remove(orderItem);
      await _context.SaveChangesAsync();
    }
  }
}

