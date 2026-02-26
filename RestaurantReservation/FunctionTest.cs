using RestaurantReservation.Db;
using RestaurantReservation.Db.Services;

namespace RestaurantReservation;

public class FunctionTest
{
  public async Task Test()
  {
    Console.WriteLine("Testing TotalRevenue function...");
    using var context = new  RestaurantReservationContext();
    var restaurantService = new RestaurantService(context);
    var totalRevenue = await restaurantService.GetTotalRevenueAsync(Guid.Parse("55555555-5555-5555-5555-555555555555"));

    Console.WriteLine($"Total revenue for restaurant 55555555-5555-5555-5555-55555555555: {totalRevenue:C}");
  }
}