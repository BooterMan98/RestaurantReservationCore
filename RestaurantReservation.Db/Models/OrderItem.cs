namespace RestaurantReservation.Db.Models;

public class OrderItem
{
  public Guid OrderItemId { get; set; } = Guid.NewGuid();
  public Guid MenuItemId { get; set; }
  public Guid OrderId { get; set; }
  public required int Quantity { get; set; }

  // Navigation

  public MenuItem? MenuItem { get; set; }
  public Order? Order { get; set; }
  
}