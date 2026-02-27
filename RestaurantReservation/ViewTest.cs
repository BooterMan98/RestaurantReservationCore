using RestaurantReservation.Db;
using RestaurantReservation.Db.Repositories;

namespace RestaurantReservation;

class ViewTest
{
  public async Task Test()
  {
    Console.WriteLine("Testing ReservationDetails view...");
    using var context = new  RestaurantReservationContext();
    var reservationService = new ReservationRepository(context);
    var reservationDetails = await reservationService.GetReservationDetailsForEmployee(Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2"));

    Console.WriteLine("Reservations for employee bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbb2:");
    foreach (var detail in reservationDetails)
    {
      Console.WriteLine($"Reservation ID: {detail.ReservationId}, Restaurant: {detail.RestaurantName}, " +
                        $"Customer: {detail.FirstName} {detail.LastName} ({detail.Email})");
    }
  }
}