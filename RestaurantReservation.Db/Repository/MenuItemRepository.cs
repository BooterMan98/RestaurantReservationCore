using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class MenuItemRepository(RestaurantReservationContext context): IService<MenuItem>
{
  private RestaurantReservationContext _context = context;

public async Task CreateAsync(MenuItem entity)
  {
    _context.MenuItems.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<MenuItem?> GetByIdAsync(Guid id)
  {
    return await _context.MenuItems.FindAsync(id);
  }

  public async Task<IEnumerable<MenuItem>> GetAllAsync()
  {
    return await _context.MenuItems.ToListAsync();
  }

  public async Task UpdateAsync(MenuItem entity)
  {
    _context.MenuItems.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var menuItem = await _context.MenuItems.FindAsync(id);
    if (menuItem != null)
    {
      _context.MenuItems.Remove(menuItem);
      await _context.SaveChangesAsync();
    }
  }

  public async Task<IEnumerable<MenuItem>> ListOrderedMenuItems(Guid reservationId)
  {
    return await _context.MenuItems
      .Where(mi => mi.OrderItems != null && mi.OrderItems.Any(oi => oi.Order != null && oi.Order.ReservationId == reservationId) )
      .ToListAsync();
  }
}

