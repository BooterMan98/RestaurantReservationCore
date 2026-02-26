using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class RestaurantDetailsView : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            CREATE VIEW ReservationDetails
            AS
            SELECT dbo.Reservations.ReservationId, dbo.Reservations.CustomerId, dbo.Reservations.RestaurantId, dbo.Reservations.TableId, dbo.Reservations.ReservationDate, dbo.Reservations.PartySize, dbo.Customers.FirstName, dbo.Customers.LastName, dbo.Customers.Email, 
                        dbo.Customers.PhoneNumber AS CustomerPhoneNumber, dbo.Restaurants.Name AS RestaurantName, dbo.Restaurants.Address, dbo.Restaurants.PhoneNumber AS RestaurantPhoneNumber, dbo.Restaurants.OpeningHours
            FROM   dbo.Reservations INNER JOIN
                        dbo.Customers ON dbo.Reservations.CustomerId = dbo.Customers.CustomerId INNER JOIN
                        dbo.Restaurants ON dbo.Reservations.RestaurantId = dbo.Restaurants.RestaurantId
        """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP VIEW ReservationDetails");
        }
    }
}
