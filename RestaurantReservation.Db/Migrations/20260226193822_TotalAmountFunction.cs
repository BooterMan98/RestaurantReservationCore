using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantReservation.Db.Migrations
{
    /// <inheritdoc />
    public partial class TotalAmountFunction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            Create function fn_TotalRevenue 
            (
                @RestaurantId UniqueIdentifier
            )
            returns decimal as
            begin
                declare @Total Decimal
                select @Total = sum(O.TotalAmount)
                From Orders O
                Join Reservations R ON R.ReservationId = O.ReservationId
                where R.RestaurantId = @RestaurantId
                return IsNull(@Total, 0)
                end
            """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("Drop function fn_TotalRevenue");
        }

    }
}
