using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Microsoft.VisualBasic;
using RestaurantReservation.Db;
using RestaurantReservation.Db.Interfaces;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation;

public class DemoTest
{
  private RestaurantRepository restaurantService;
  private CustomerRepository  customerService;
  private EmployeeRepository employeeService;
  private  MenuItemRepository menuItemService;
  private OrderItemRepository orderItemService;
  private OrderRepository orderService;
  private ReservationRepository reservationService;
  private TableRepository tableService;

  private Restaurant restaurant;
  private Customer customer;
  private Employee employee;
  private Table table;
  private MenuItem menuItem;
  private Reservation reservation;
  private Order order;
  private OrderItem orderItem;


  public DemoTest(RestaurantReservationContext context)
  {
    restaurantService = new(context);
    customerService = new(context);
    employeeService = new(context);
    menuItemService = new(context);
    orderItemService = new(context);
    orderService = new(context);
    reservationService = new(context);
    tableService = new(context);

    restaurant = new Restaurant()
    {
      Name = "Big Tony",
      Address = "Vina del mar",
      PhoneNumber = "000 000 000",
      OpeningHours = "8:00 - 16:00",
    };


    customer = new Customer()
    {
      FirstName = "Cesar",
      LastName = "Paulangelo",
      Email = "MyMail@mail.com",
      PhoneNumber = "000 000 001",
    };


    employee = new Employee()
    {
      FirstName = "Arturo",
      LastName = "Prat",
      Position = "Manager",
      RestaurantId = restaurant.RestaurantId
    };

    
    table = new Table()
    {
      Capacity = 4,
      RestaurantId = restaurant.RestaurantId
    };

    menuItem = new MenuItem()
    {
      Name = "Pasta",
      Description = "A pasta",
      Price = 4,
      RestaurantId = restaurant.RestaurantId
    };

    reservation = new Reservation()
    {
      PartySize = 2,
      ReservationDate = new DateTime(),
      CustomerId = customer.CustomerId,
      RestaurantId = restaurant.RestaurantId,
      TableId = table.TableId,
    };
    
    order = new Order()
    {
      OrderDate = new DateTime(),
      TotalAmount = 8,
      ReservationId = reservation.ReservationId,
      EmployeeId = employee.EmployeeId,
    };


    orderItem = new OrderItem()
    {
      Quantity = 2,
      MenuItemId = menuItem.MenuItemId,
      OrderId = order.OrderId
    };

  }

  public async Task Test()
  {

    // Entities Creation

    Console.WriteLine("Running Creation tests...");

    await restaurantService.CreateAsync(restaurant);
    await printRestaurantResults(restaurant.RestaurantId);

    await customerService.CreateAsync(customer);
    await printCustomerResults(customer.CustomerId);
    
    await employeeService.CreateAsync(employee);
    await printEmployeeResults(employee.EmployeeId);
    
    await tableService.CreateAsync(table);
    await printTableResults(table.TableId);
    
    await menuItemService.CreateAsync(menuItem);
    await printMenuItemResults(menuItem.MenuItemId);
    
    await reservationService.CreateAsync(reservation);
    await printReservationResults(reservation.ReservationId);
    
    await orderService.CreateAsync(order);
    await printOrderResults(order.OrderId);
    
    await orderItemService.CreateAsync(orderItem);
    await printOrderItemResults(orderItem.OrderItemId);

  
    // entities update

    Console.WriteLine("Running Update tests...");

    restaurant.Name = "Small Tony";
    customer.FirstName = "Caesar";
    employee.FirstName = "Arthur";
    table.Capacity = 6;
    menuItem.Price = 5;
    reservation.PartySize = 3;
    order.TotalAmount = 5;
    orderItem.Quantity = 3;

    await restaurantService.UpdateAsync(restaurant);
    await printRestaurantResults(restaurant.RestaurantId);

    await customerService.UpdateAsync(customer);
    await printCustomerResults(customer.CustomerId);

    await employeeService.UpdateAsync(employee);
    await printEmployeeResults(employee.EmployeeId);

    await tableService.UpdateAsync(table);
    await printTableResults(table.TableId);
    
    await menuItemService.UpdateAsync(menuItem);
    await printMenuItemResults(menuItem.MenuItemId);
    
    await reservationService.UpdateAsync(reservation);
    await printReservationResults(reservation.ReservationId);
    
    await orderService.UpdateAsync(order);
    await printOrderResults(order.OrderId);
    
    await orderItemService.UpdateAsync(orderItem);
    await printOrderItemResults(orderItem.OrderItemId);


    // entities deletion

    Console.WriteLine("Running Deletion tests...");

    await orderItemService.DeleteAsync(orderItem.OrderItemId);
    await printOrderItemResults(orderItem.OrderItemId);

    await orderService.DeleteAsync(order.OrderId);
    await printOrderResults(order.OrderId);

    await reservationService.DeleteAsync(reservation.ReservationId);
    await printReservationResults(reservation.ReservationId);

    await menuItemService.DeleteAsync(menuItem.MenuItemId);
    await printMenuItemResults(menuItem.MenuItemId);

    await tableService.DeleteAsync(table.TableId);
    await printTableResults(table.TableId);

    await employeeService.DeleteAsync(employee.EmployeeId);
    await printEmployeeResults(employee.EmployeeId);

    await customerService.DeleteAsync(customer.CustomerId);
    await printCustomerResults(customer.CustomerId);

    await restaurantService.DeleteAsync(restaurant.RestaurantId);
    await printRestaurantResults(restaurant.RestaurantId);

  }

  private async Task printRestaurantResults(Guid restaurantId)
  {
    var restaurant = await restaurantService.GetByIdAsync(restaurantId);
    if (restaurant == null)
    {
      Console.WriteLine($"Restaurant with ID {restaurantId} not found.");
      return;
    }
    Console.WriteLine($"{restaurant.RestaurantId}: {restaurant.Name}, {restaurant.Address}, {restaurant.PhoneNumber}, {restaurant.OpeningHours}");
  }

  private async Task printCustomerResults(Guid customerId)
  {
    var customer = await customerService.GetByIdAsync(customerId);
    if (customer == null)
    {
      Console.WriteLine($"Customer with ID {customerId} not found.");
      return;
    }
    Console.WriteLine($"{customer.CustomerId}: {customer.FirstName} {customer.LastName}, {customer.Email}, {customer.PhoneNumber}");
  }

  private async Task printEmployeeResults(Guid employeeId)
  {
    var employee = await employeeService.GetByIdAsync(employeeId);
    if (employee == null)
    {
      Console.WriteLine($"Employee with ID {employeeId} not found.");
      return;
    }
    Console.WriteLine($"{employee.EmployeeId}: {employee.FirstName} {employee.LastName}, {employee.Position}, Restaurant: {employee.Restaurant?.Name}");
  }

  private async Task printTableResults(Guid tableId)
  {
    var table = await tableService.GetByIdAsync(tableId);
    if (table == null)
    {
      Console.WriteLine($"Table with ID {tableId} not found.");
      return;
    }
    Console.WriteLine($"{table.TableId}: Capacity: {table.Capacity}, Restaurant: {table.Restaurant?.Name}");
  }

  private async Task printMenuItemResults(Guid menuItemId)
  {
    var menuItem = await menuItemService.GetByIdAsync(menuItemId);
    if (menuItem == null)
    {
      Console.WriteLine($"MenuItem with ID {menuItemId} not found.");
      return;
    }
    Console.WriteLine($"{menuItem.MenuItemId}: {menuItem.Name}, {menuItem.Description}, Price: {menuItem.Price}, Restaurant: {menuItem.Restaurant?.Name}");
  }

  private async Task printOrderResults(Guid orderId) 
  {
    var order = await orderService.GetByIdAsync(orderId);
    if (order == null)
    {
      Console.WriteLine($"Order with ID {orderId} not found.");
      return;
    }
    Console.WriteLine($"{order.OrderId}: OrderDate: {order.OrderDate}, TotalAmount: {order.TotalAmount}, Reservation: {order.ReservationId}, Employee: {order.EmployeeId}");
  }

  private async Task printOrderItemResults(Guid orderItemId) 
  {
    var orderItem = await orderItemService.GetByIdAsync(orderItemId);
    if (orderItem == null)
    {
      Console.WriteLine($"OrderItem with ID {orderItemId} not found.");
      return;
    }
    Console.WriteLine($"{orderItem.OrderItemId}: Quantity: {orderItem.Quantity}, MenuItem: {orderItem.MenuItem?.Name}, Order: {orderItem.OrderId}");
  }

  private async Task printReservationResults(Guid reservationId) 
  {
    var reservation = await reservationService.GetByIdAsync(reservationId);
    if (reservation == null)
    {
      Console.WriteLine($"Reservation with ID {reservationId} not found.");
      return;
    }
    Console.WriteLine($"{reservation.ReservationId}: PartySize: {reservation.PartySize}, ReservationDate: {reservation.ReservationDate}, Customer: {reservation.CustomerId} Restaurant: {reservation.RestaurantId}, Table: {reservation.TableId}");
  }
}