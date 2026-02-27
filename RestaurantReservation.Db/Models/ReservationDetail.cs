namespace RestaurantReservation.Db.Models;

public class ReservationDetail
{
  // Reservation information
  public Guid ReservationId { get; set; }
  public Guid CustomerId { get; set; }
  public Guid RestaurantId { get; set; }
  public Guid TableId { get; set; }

  public DateTime ReservationDate { get; set; }
  public int PartySize { get; set; }

  // Customer information
  public string FirstName { get; set; } = default!;
  public string LastName { get; set; } = default!;
  public string Email { get; set; } = default!;
  public string CustomerPhoneNumber { get; set; } = default!;

  // Restaurant information
  public string RestaurantName { get; set; } = default!;
  public string Address { get; set; } = default!;
  public string RestaurantPhoneNumber { get; set; } = default!;
  public string OpeningHours { get; set; } = default!;
}