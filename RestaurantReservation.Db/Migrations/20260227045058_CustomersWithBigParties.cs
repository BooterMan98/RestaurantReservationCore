using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class CustomersWithBigParties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            Create Procedure sp_CustomersWithBigParties
            (@partySize INT)
            as
            Select distinct C.* 
            From Customers C
            Join Reservations R on R.CustomerId = C.CustomerId
            where R.PartySize >= @PartySize
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP PROCEDURE sp_CustomersWithBigParties");
        }
    }
}
