using System;
using System.Collections.Generic;

namespace FlightFinder.BDD.Models;

public enum SortOrder { PriceAsc, PriceDesc, DepartureAsc }

public class SearchRequest
{
    public string Origin      { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;
    public DateOnly? DepartureDate { get; set; }
    public int PassengerCount { get; set; }
    public decimal? MaxPrice  { get; set; }
    public SortOrder Sort     { get; set; } = SortOrder.PriceAsc;
}

public class SearchResult
{
    public bool Success           { get; set; }
    public string? ErrorMessage   { get; set; }
    public string? InfoMessage    { get; set; }
    public List<Flight> Flights   { get; set; } = new();
}
