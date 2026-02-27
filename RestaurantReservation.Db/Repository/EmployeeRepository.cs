using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class EmployeeRepository(RestaurantReservationContext context): IService<Employee>
{
  private RestaurantReservationContext _context = context;


public async Task CreateAsync(Employee entity)
  {
    _context.Employees.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<Employee?> GetByIdAsync(Guid id)
  {
    return await _context.Employees.FindAsync(id);
  }

  public async Task<IEnumerable<Employee>> GetAllAsync()
  {
    return await _context.Employees.ToListAsync();
  }

  public async Task UpdateAsync(Employee entity)
  {
    _context.Employees.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var customer = await _context.Employees.FindAsync(id);
    if (customer != null)
    {
      _context.Employees.Remove(customer);
      await _context.SaveChangesAsync();
    }
  }

  /// <summary>
  /// Lists all employees with the position of "Manager".
  /// </summary>
  /// <returns></returns>
  public async Task<IEnumerable<Employee>> ListManagers()
  {
    return await _context.Employees.Where(e => e.Position == "Manager").ToListAsync();
  }
}

