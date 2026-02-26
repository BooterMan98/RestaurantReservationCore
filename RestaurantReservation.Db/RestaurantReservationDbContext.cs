using System.Runtime.CompilerServices;
using Microsoft.EntityFrameworkCore;
using RestaurantReservation.Db.Models;
using RestaurantReservation.Db.Seeds;

namespace RestaurantReservation.Db;

public class RestaurantReservationContext: DbContext
{
  public DbSet<Restaurant> Restaurants { get; set; }
  public DbSet<Customer> Customers { get; set; }
  public DbSet<Employee> Employees { get; set; }
  public DbSet<Table> Tables { get; set; }
  public DbSet<MenuItem> MenuItems { get; set; }
  public DbSet<Reservation> Reservations { get; set; }
  public DbSet<OrderItem> OrderItems { get; set; }
  public DbSet<Order> Orders { get; set; }

  public DbSet<ReservationDetail> ReservationDetails { get; set; }

  public Decimal GetTotalAmountOfRestaurant(Guid restaurantId) => throw new NotSupportedException();
  public SeedData InitialData { get; init; } = new ();

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlServer(
      "Data Source=localhost;Initial Catalog=RestaurantReservationCore;Integrated Security=True;Persist Security Info=False;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Command Timeout=0"
    );
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  { 

    modelBuilder.Entity<Restaurant>().HasData(InitialData.Restaurants);
    modelBuilder.Entity<Customer>().HasData(InitialData.Customers);
    modelBuilder.Entity<Employee>().HasData(InitialData.Employees);
    modelBuilder.Entity<Reservation>().HasData(InitialData.Reservations);
    modelBuilder.Entity<MenuItem>().HasData(InitialData.MenuItems);
    modelBuilder.Entity<Table>().HasData(InitialData.Tables);
    modelBuilder.Entity<OrderItem>().HasData(InitialData.OrderItems);
    modelBuilder.Entity<Order>().HasData(InitialData.Orders);

        modelBuilder.Entity<ReservationDetail>()
      .ToView("ReservationDetails")
      .HasNoKey();


    modelBuilder.HasDbFunction(typeof(RestaurantReservationContext)
      .GetMethod(nameof(GetTotalAmountOfRestaurant)))
      .HasName("fn_TotalRevenue");
  }

}