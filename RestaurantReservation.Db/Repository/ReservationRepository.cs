using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;

namespace RestaurantReservation.Db.Repositories;

public class ReservationRepository(RestaurantReservationContext context): IService<Reservation>
{
  private RestaurantReservationContext _context = context;


public async Task CreateAsync(Reservation entity)
  {
    _context.Reservations.Add(entity);
    await _context.SaveChangesAsync();
  }

  public async Task<Reservation?> GetByIdAsync(Guid id)
  {
    return await _context.Reservations.FindAsync(id);
  }

  public async Task<IEnumerable<Reservation>> GetAllAsync()
  {
    return await _context.Reservations.ToListAsync();
  }

  public async Task UpdateAsync(Reservation entity)
  {
    _context.Reservations.Update(entity);
    await _context.SaveChangesAsync();
  }

  public async Task DeleteAsync(Guid id)
  {
    var reservation = await _context.Reservations.FindAsync(id);
    if (reservation != null)
    {
      _context.Reservations.Remove(reservation);
      await _context.SaveChangesAsync();
    }
  }
  /// <summary>
  /// Lists all reservations for a specific customer.
  /// </summary>
  /// <param name="customerId"></param>
  /// <returns></returns>
  public async Task<IEnumerable<Reservation>> GetReservationsByCustomer(Guid customerId)
  {
    return await _context.Reservations.Where(r => r.CustomerId == customerId).ToListAsync();
  }

  public async Task<IEnumerable<ReservationDetail>> GetReservationDetailsForEmployee(Guid employeeId)
  {
    return await _context.ReservationDetails
      .Join(_context.Employees,
        rd => rd.RestaurantId,
        e => e.RestaurantId,
        (rd, e) => new { rd, e })
      .Where(join => join.e.EmployeeId == employeeId)
      .Select(join => join.rd)
      .ToListAsync();
  }
}

