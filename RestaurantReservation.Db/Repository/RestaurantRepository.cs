
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class RestaurantRepository(RestaurantReservationContext context): IService<Restaurant>
{
  private RestaurantReservationContext _context = context;


public async Task CreateAsync(Restaurant entity)
  {
    _context.Restaurants.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<Restaurant?> GetByIdAsync(Guid id)
  {
    return await _context.Restaurants.FindAsync(id);
  }

  public async Task<IEnumerable<Restaurant>> GetAllAsync()
  {
    return await _context.Restaurants.ToListAsync();
  }

  public async Task UpdateAsync(Restaurant entity)
  {
    _context.Restaurants.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var restaurant = await _context.Restaurants.FindAsync(id);
    if (restaurant != null)
    {
      _context.Restaurants.Remove(restaurant);
      await _context.SaveChangesAsync();
    }
  }

  public async Task<decimal> GetTotalRevenueAsync(Guid restaurantId)
  {

    return await context.Restaurants.Select(_ => _context.GetTotalAmountOfRestaurant(restaurantId)).FirstOrDefaultAsync();
  }
}

