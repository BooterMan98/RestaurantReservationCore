namespace RestaurantReservation.Db.Models;

public class Employee
{
  public Guid EmployeeId { get; set; } = Guid.NewGuid();
  public Guid RestaurantId { get; set; }
  public required string FirstName { get; set; }
  public required string LastName { get; set; }
  public required string Position { get; set; }

// Navigation
  public ICollection<Order>? Orders { get; set; }
  public Restaurant? Restaurant {get; set; }
  
}