using Microsoft.EntityFrameworkCore;
using TaxiParkMobile.Models;

namespace TaxiParkMobile.Data;

public class TaxiDbContext : DbContext
{
    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Trip> Trips { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connString = "Host=10.0.2.2;Port=5433;Database=TaxiParkDb;Username=postgres;Password=postgres123";
        optionsBuilder.UseNpgsql(connString);
    }
}