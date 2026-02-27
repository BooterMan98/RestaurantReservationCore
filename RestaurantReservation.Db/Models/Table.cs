using Microsoft.EntityFrameworkCore;

namespace RestaurantReservation.Db.Models;

public class Table
{
  public Guid TableId { get; set; } = Guid.NewGuid();
  public Guid? RestaurantId { get; set; }
  public int Capacity { get; set; }

  // Navigation
  [DeleteBehavior(DeleteBehavior.NoAction)]
  public ICollection<Reservation>? Reservations { get; set; }
  public Restaurant? Restaurant { get; set; }
}
