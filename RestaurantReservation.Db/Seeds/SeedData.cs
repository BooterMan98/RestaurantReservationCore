namespace RestaurantReservation.Db.Seeds;

using RestaurantReservation.Db.Models;

public readonly struct SeedData
{
  public List<Restaurant> Restaurants { get; }
  public List<Customer> Customers { get; }
  public List<Employee> Employees { get; }
  public List<Table> Tables { get; }
  public List<MenuItem> MenuItems { get; }
  public List<Reservation> Reservations { get; }
  public List<Order> Orders { get; }
  public List<OrderItem> OrderItems { get; }

  public SeedData()
  {
    Restaurants =
    [
      new() { RestaurantId = Guid.Parse("11111111-1111-1111-1111-111111111111"), Name = "Ocean Grill", Address = "123 Harbor St", PhoneNumber = "555-0101", OpeningHours = "09:00-22:00" },
      new() { RestaurantId = Guid.Parse("22222222-2222-2222-2222-222222222222"), Name = "Mountain Bistro", Address = "456 Summit Ave", PhoneNumber = "555-0102", OpeningHours = "10:00-23:00" },
      new() { RestaurantId = Guid.Parse("33333333-3333-3333-3333-333333333333"), Name = "City Diner", Address = "789 Central Blvd", PhoneNumber = "555-0103", OpeningHours = "07:00-21:00" },
      new() { RestaurantId = Guid.Parse("44444444-4444-4444-4444-444444444444"), Name = "Garden Table", Address = "321 Green Way", PhoneNumber = "555-0104", OpeningHours = "08:00-20:00" },
      new() { RestaurantId = Guid.Parse("55555555-5555-5555-5555-555555555555"), Name = "Sunset Eatery", Address = "654 West End", PhoneNumber = "555-0105", OpeningHours = "11:00-00:00" }
    ];

    Customers =
    [
      new() { CustomerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1"), FirstName = "Liam", LastName = "Carter", Email = "liam.carter@example.com", PhoneNumber = "555-1001" },
      new() { CustomerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa2"), FirstName = "Emma", LastName = "Brooks", Email = "emma.brooks@example.com", PhoneNumber = "555-1002" },
      new() { CustomerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa3"), FirstName = "Noah", LastName = "Bennett", Email = "noah.bennett@example.com", PhoneNumber = "555-1003" },
      new() { CustomerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa4"), FirstName = "Olivia", LastName = "Reed", Email = "olivia.reed@example.com", PhoneNumber = "555-1004" },
      new() { CustomerId = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa5"), FirstName = "Mason", LastName = "Hayes", Email = "mason.hayes@example.com", PhoneNumber = "555-1005" }
    ];

    Employees =
    [
      new() { EmployeeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb1"), RestaurantId = Restaurants[0].RestaurantId, FirstName = "Ava", LastName = "Turner", Position = "Manager" },
      new() { EmployeeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"), RestaurantId = Restaurants[1].RestaurantId, FirstName = "Ethan", LastName = "Price", Position = "Chef" },
      new() { EmployeeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb3"), RestaurantId = Restaurants[2].RestaurantId, FirstName = "Sophia", LastName = "Ward", Position = "Server" },
      new() { EmployeeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb4"), RestaurantId = Restaurants[3].RestaurantId, FirstName = "James", LastName = "Cole", Position = "Host" },
      new() { EmployeeId = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb5"), RestaurantId = Restaurants[4].RestaurantId, FirstName = "Mia", LastName = "Scott", Position = "Bartender" }
    ];

    Tables =
    [
      new() { TableId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc1"), RestaurantId = Restaurants[0].RestaurantId, Capacity = 2, Reservations = [] },
      new() { TableId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc2"), RestaurantId = Restaurants[1].RestaurantId, Capacity = 4, Reservations = [] },
      new() { TableId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc3"), RestaurantId = Restaurants[2].RestaurantId, Capacity = 6, Reservations = [] },
      new() { TableId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc4"), RestaurantId = Restaurants[3].RestaurantId, Capacity = 4, Reservations = [] },
      new() { TableId = Guid.Parse("cccccccc-cccc-cccc-cccc-ccccccccccc5"), RestaurantId = Restaurants[4].RestaurantId, Capacity = 8, Reservations = [] }
    ];

    MenuItems =
    [
      new() { MenuItemId = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd1"), RestaurantId = Restaurants[0].RestaurantId, Name = "Margherita Pizza", Description = "Classic tomato, mozzarella, basil", Price = 12.50m, OrderItems = [] },
      new() { MenuItemId = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd2"), RestaurantId = Restaurants[1].RestaurantId, Name = "Caesar Salad", Description = "Romaine, parmesan, croutons", Price = 9.25m, OrderItems = [] },
      new() { MenuItemId = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd3"), RestaurantId = Restaurants[2].RestaurantId, Name = "Grilled Salmon", Description = "Lemon butter sauce and greens", Price = 18.75m, OrderItems = [] },
      new() { MenuItemId = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd4"), RestaurantId = Restaurants[3].RestaurantId, Name = "Beef Burger", Description = "Cheddar, lettuce, tomato, fries", Price = 14.00m, OrderItems = [] },
      new() { MenuItemId = Guid.Parse("dddddddd-dddd-dddd-dddd-ddddddddddd5"), RestaurantId = Restaurants[4].RestaurantId, Name = "Tiramisu", Description = "Coffee-soaked ladyfingers", Price = 7.50m, OrderItems = [] }
    ];

    Reservations =
    [
      new() { ReservationId = Guid.Parse("99999999-9999-9999-9999-999999999991"), CustomerId = Customers[0].CustomerId, RestaurantId = Restaurants[0].RestaurantId, TableId = Tables[0].TableId, ReservationDate = new DateTime(2026, 2, 1, 18, 0, 0, DateTimeKind.Utc), PartySize = 2, Orders = [] },
      new() { ReservationId = Guid.Parse("99999999-9999-9999-9999-999999999992"), CustomerId = Customers[1].CustomerId, RestaurantId = Restaurants[1].RestaurantId, TableId = Tables[1].TableId, ReservationDate = new DateTime(2026, 2, 2, 19, 0, 0, DateTimeKind.Utc), PartySize = 4, Orders = [] },
      new() { ReservationId = Guid.Parse("99999999-9999-9999-9999-999999999993"), CustomerId = Customers[2].CustomerId, RestaurantId = Restaurants[2].RestaurantId, TableId = Tables[2].TableId, ReservationDate = new DateTime(2026, 2, 3, 20, 0, 0, DateTimeKind.Utc), PartySize = 3, Orders = [] },
      new() { ReservationId = Guid.Parse("99999999-9999-9999-9999-999999999994"), CustomerId = Customers[3].CustomerId, RestaurantId = Restaurants[3].RestaurantId, TableId = Tables[3].TableId, ReservationDate = new DateTime(2026, 2, 4, 17, 30, 0, DateTimeKind.Utc), PartySize = 5, Orders = [] },
      new() { ReservationId = Guid.Parse("99999999-9999-9999-9999-999999999995"), CustomerId = Customers[4].CustomerId, RestaurantId = Restaurants[4].RestaurantId, TableId = Tables[4].TableId, ReservationDate = new DateTime(2026, 2, 5, 21, 0, 0, DateTimeKind.Utc), PartySize = 6, Orders = [] }
    ];

    Orders =
    [
      new() { OrderId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff1"), ReservationId = Reservations[0].ReservationId, EmployeeId = Employees[0].EmployeeId, OrderDate = new DateTime(2026, 1, 10, 12, 30, 0, DateTimeKind.Utc), TotalAmount = 12.50m, OrderItems = [] },
      new() { OrderId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff2"), ReservationId = Reservations[1].ReservationId, EmployeeId = Employees[1].EmployeeId, OrderDate = new DateTime(2026, 1, 11, 13, 15, 0, DateTimeKind.Utc), TotalAmount = 18.50m, OrderItems = [] },
      new() { OrderId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff3"), ReservationId = Reservations[2].ReservationId, EmployeeId = Employees[2].EmployeeId, OrderDate = new DateTime(2026, 1, 12, 18, 45, 0, DateTimeKind.Utc), TotalAmount = 27.00m, OrderItems = [] },
      new() { OrderId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff4"), ReservationId = Reservations[3].ReservationId, EmployeeId = Employees[3].EmployeeId, OrderDate = new DateTime(2026, 1, 13, 19, 10, 0, DateTimeKind.Utc), TotalAmount = 14.00m, OrderItems = [] },
      new() { OrderId = Guid.Parse("ffffffff-ffff-ffff-ffff-fffffffffff5"), ReservationId = Reservations[4].ReservationId, EmployeeId = Employees[4].EmployeeId, OrderDate = new DateTime(2026, 1, 14, 20, 5, 0, DateTimeKind.Utc), TotalAmount = 22.50m, OrderItems = [] }
    ];

    OrderItems =
    [
      new() { OrderItemId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee1"), MenuItemId = MenuItems[0].MenuItemId, OrderId = Orders[0].OrderId, Quantity = 1 },
      new() { OrderItemId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee2"), MenuItemId = MenuItems[1].MenuItemId, OrderId = Orders[1].OrderId, Quantity = 2 },
      new() { OrderItemId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee3"), MenuItemId = MenuItems[2].MenuItemId, OrderId = Orders[2].OrderId, Quantity = 1 },
      new() { OrderItemId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee4"), MenuItemId = MenuItems[3].MenuItemId, OrderId = Orders[3].OrderId, Quantity = 3 },
      new() { OrderItemId = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeee5"), MenuItemId = MenuItems[4].MenuItemId, OrderId = Orders[4].OrderId, Quantity = 2 }
    ];
  }
}
