using System;

namespace FlightFinder.BDD.Models;

public enum FlightStatus
{
    Scheduled,
    Delayed,
    Cancelled
}

public class Flight
{
    public string FlightNumber { get; set; } = string.Empty;
    public string Origin      { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateOnly DepartureDate { get; set; }
    public TimeOnly DepartureTime { get; set; }
    public int TotalSeats        { get; set; }
    public int AvailableSeats    { get; set; }
    public decimal PricePerSeat  { get; set; }
    public FlightStatus Status   { get; set; }
}
