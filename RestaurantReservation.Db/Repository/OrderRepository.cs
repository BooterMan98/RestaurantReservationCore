using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class OrderRepository(RestaurantReservationContext context): IService<Order>
{
  private RestaurantReservationContext _context = context;


public async Task CreateAsync(Order entity)
  {
    _context.Orders.Add(entity);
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

  public async Task UpdateAsync(Order entity)
  {
    _context.Orders.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var order = await _context.Orders.FindAsync(id);
    if (order != null)
    {
      _context.Orders.Remove(order);
      await _context.SaveChangesAsync();
    }
  }


  public async Task<decimal> CalculateAverageOrderAmount(Guid employeeId)
  {
    return await _context.Orders
      .Where(o => o.EmployeeId == employeeId)
      .Select(o=> o.TotalAmount)
      .AverageAsync();
  }


 public async Task<IEnumerable<Order>> ListOrdersAndMenuItems(Guid reservationId)
  {
    return await _context.Orders
      .Where(o => o.ReservationId == reservationId)
      .Include(o => o.OrderItems)
        .ThenInclude(oi => oi.MenuItem)
      .ToListAsync();
  } 
}

