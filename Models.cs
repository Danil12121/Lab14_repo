using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxiParkMobile.Models;

public enum DriverStatus { Available = 0, OnTrip = 1, DayOff = 2 }

public class Driver
{
    [Key]
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public string LicenseNumber { get; set; } = null!;
    public DateTime HireDate { get; set; }
    public decimal Salary { get; set; }
    public DriverStatus Status { get; set; }
    
    public List<Trip> Trips { get; set; } = new();
}

public enum CarType { Sedan = 0, Minivan = 1, SUV = 2 }

public class Car
{
    [Key]
    public int Id { get; set; }
    public string LicensePlate { get; set; } = null!;
    public string Model { get; set; } = null!;
    public string Brand { get; set; } = null!;
    public int Year { get; set; }
    public CarType Type { get; set; }
    public decimal Mileage { get; set; }
    public DateTime LastMaintenanceDate { get; set; }
    public bool IsAvailable { get; set; }

    public List<Trip> Trips { get; set; } = new();
}

public enum TripStatus { Created = 0, InProgress = 1, Completed = 2, Cancelled = 3 }

public class Trip
{
    [Key]
    public int Id { get; set; }
    
    public int DriverId { get; set; }
    [ForeignKey("DriverId")]
    public Driver Driver { get; set; } = null!;

    public int CarId { get; set; }
    [ForeignKey("CarId")]
    public Car Car { get; set; } = null!;

    public string StartLocation { get; set; } = null!;
    public string EndLocation { get; set; } = null!;
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public decimal Distance { get; set; }
    public decimal Price { get; set; }
    public TripStatus Status { get; set; }
}