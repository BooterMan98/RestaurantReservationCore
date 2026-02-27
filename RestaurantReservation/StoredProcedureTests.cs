using RestaurantReservation.Db;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation;

class StoredProceduresTest
{
  public async Task Test()
  {
    Console.WriteLine("Testing TotalRevenue function...");
    using var context = new RestaurantReservationContext();
    var customerService = new CustomerRepository(context);
    var customersWithBigParties = await customerService.GetCustomersWithBigParties(3);
    
    Console.WriteLine("Customers with parties of 3 or more:");
    foreach (var customer in customersWithBigParties) 
    {
      Console.WriteLine($"Customer: {customer.FirstName} {customer.LastName}");
    }
  }
}