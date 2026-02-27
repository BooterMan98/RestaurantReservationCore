using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class CustomerRepository(RestaurantReservationContext context): IService<Customer>
{
  private RestaurantReservationContext _context = context;

  public async Task CreateAsync(Customer entity)
  {
    _context.Customers.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<Customer?> GetByIdAsync(Guid id)
  {
    return await _context.Customers.FindAsync(id);
  }

  public async Task<IEnumerable<Customer>> GetAllAsync()
  {
    return await _context.Customers.ToListAsync();
  }

  public async Task UpdateAsync(Customer entity)
  {
    _context.Customers.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var customer = await _context.Customers.FindAsync(id);
    if (customer != null)
    {
      _context.Customers.Remove(customer);
      await _context.SaveChangesAsync();
    }
  }

  public async Task<IEnumerable<Customer>> GetCustomersWithBigParties(int partySize)
  {
    return await _context.Customers.FromSqlInterpolated($"sp_CustomersWithBigParties {partySize}").ToListAsync();
  }
}

