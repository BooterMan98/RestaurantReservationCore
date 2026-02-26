using Microsoft.EntityFrameworkCore;

namespace RestaurantReservation.Db.Models;

public class Reservation
{
  public Guid ReservationId { get; set; } = Guid.NewGuid();
  public Guid CustomerId { get; set; }
  public Guid RestaurantId { get; set; }
  public Guid TableId { get; set; }

  public required DateTime ReservationDate { get; set; }
  public required int PartySize { get; set; }
  
  // Navigation

  [DeleteBehavior(DeleteBehavior.NoAction)]
  public ICollection<Order>? Orders { get; set; }
  public Customer? Customer { get; set; }
  public Restaurant? Restaurant { get; set; }
  public Table? Table { get; set; }

}