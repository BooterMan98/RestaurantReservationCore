using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class TableRepository(RestaurantReservationContext context): IService<Table>
{
  private RestaurantReservationContext _context = context;


public async Task CreateAsync(Table entity)
  {
    _context.Tables.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<Table?> GetByIdAsync(Guid id)
  {
    return await _context.Tables.FindAsync(id);
  }

  public async Task<IEnumerable<Table>> GetAllAsync()
  {
    return await _context.Tables.ToListAsync();
  }

  public async Task UpdateAsync(Table entity)
  {
    _context.Tables.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var table = await _context.Tables.FindAsync(id);
    if (table != null)
    {
      _context.Tables.Remove(table);
      await _context.SaveChangesAsync();
    }
  }
}
