using RestaurantReservation.Db;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation;

public class MethodTest
{

  private EmployeeRepository _employeeService;
  private ReservationRepository _reservationService;
  private MenuItemRepository _menuItemService;
  private OrderRepository _orderService1;

  private OrderRepository _orderService2;

  public MethodTest()
  {
    _employeeService = new(new RestaurantReservationContext());
    _reservationService = new(new RestaurantReservationContext());
    _menuItemService = new(new RestaurantReservationContext());
    _orderService1 = new(new RestaurantReservationContext());
    _orderService2 = new(new RestaurantReservationContext());
  }


  public async Task Test()
  {
    Console.WriteLine("Running method tests...");
    await Task.WhenAll(
      testListManagers(),
      testGetReservationsByCustomer(),
      testListOrderedMenuItems(),
      testCalculateAverageOrderAmount(),
      testListOrdersAndMenuItems()
    );
  }


  private async Task testListManagers()
  {
    var managers = await _employeeService.ListManagers();
    Console.WriteLine("Managers:");
    foreach (var manager in managers)
    {
      Console.WriteLine(manager.FirstName + " " + manager.LastName);
    }
  }

  private async Task testGetReservationsByCustomer()
  {
    var customerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1");
    var reservations = await _reservationService.GetReservationsByCustomer(customerId);
    Console.WriteLine($"Reservations for customer {customerId}:");
    foreach (var reservation in reservations)
    {
      Console.WriteLine($"Reservation ID: {reservation.ReservationId}, Date: {reservation.ReservationDate}");
    }
  }

  private async Task testListOrderedMenuItems()
  {
    var reservationId = Guid.Parse("99999999-9999-9999-9999-999999999991");
    var menuItems = await _menuItemService.ListOrderedMenuItems(reservationId);
    Console.WriteLine($"Menu items ordered for reservation {reservationId}:");
    foreach (var menuItem in menuItems)
    {
      Console.WriteLine(menuItem.Name);
    }
  }

  private async Task testListOrdersAndMenuItems()
  {
    var reservationId = Guid.Parse("99999999-9999-9999-9999-999999999991");
    var orders = await _orderService1.ListOrdersAndMenuItems(reservationId);
    Console.WriteLine($"Orders and menu items for reservation {reservationId}:");
    foreach (var order in orders)
    {
      Console.WriteLine($"Order ID: {order.OrderId}, Total Amount: {order.TotalAmount:C}");
      foreach (var orderItem in order.OrderItems)
      {
        Console.WriteLine($"  - {orderItem.MenuItem.Name} x{orderItem.Quantity}");
      }
    }
  }

  private async Task testCalculateAverageOrderAmount()
  {
    var employeeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1");
    var averageAmount = await _orderService2.CalculateAverageOrderAmount(employeeId);
    Console.WriteLine($"Average order amount for employee {employeeId}: {averageAmount:C}");
  }

}
