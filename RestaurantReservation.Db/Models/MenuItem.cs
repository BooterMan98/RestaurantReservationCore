namespace RestaurantReservation.Db.Models;

public class MenuItem
{
  public Guid MenuItemId { get; set; } = Guid.NewGuid();
  public Guid RestaurantId { get; set; }
  public required string Name { get; set; }
  public required string Description { get; set; }
  public required decimal Price { get; set; }

  public ICollection<OrderItem>? OrderItems { get; set; }

  public Restaurant? Restaurant { get; set; }
  
}