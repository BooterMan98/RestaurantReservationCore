using Microsoft.EntityFrameworkCore;

namespace RestaurantReservation.Db.Models;

public class Order
{
  public Guid OrderId { get; set; } = Guid.NewGuid();
  public Guid ReservationId { get; set; }
  public Guid EmployeeId { get; set; }

  public required DateTime OrderDate { get; set; }
  public required decimal TotalAmount { get; set; } 



  // navigation
[DeleteBehavior(DeleteBehavior.NoAction)]
  public ICollection<OrderItem>? OrderItems { get; set; }

  public Restaurant? Restaurant { get; set; }

}