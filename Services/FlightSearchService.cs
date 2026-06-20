using System;
using System.Collections.Generic;
using System.Linq;
using FlightFinder.BDD.Models;

namespace FlightFinder.BDD.Services;

/// <summary>
/// In-memory implementation of the flight search service.
/// Simulates the business logic of the Flight Finder system.
/// </summary>
public class FlightSearchService
{
    private readonly List<Flight> _database = new();

    // ── Database seeding ────────────────────────────────────────

    public void SeedFlight(Flight flight) => _database.Add(flight);

    public void ClearDatabase() => _database.Clear();

    // ── Search ──────────────────────────────────────────────────

    public SearchResult Search(SearchRequest request)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(request.Origin))
            return Fail("Origin airport is required.");

        if (string.IsNullOrWhiteSpace(request.Destination))
            return Fail("Destination airport is required.");

        if (request.DepartureDate is null)
            return Fail("Departure date is required.");

        if (request.DepartureDate.Value < DateOnly.FromDateTime(DateTime.Today))
            return Fail("Departure date cannot be in the past.");

        if (request.PassengerCount < 1)
            return Fail("Passenger count must be at least 1.");

        // Filter
        var filtered = _database
            .Where(f => f.Origin.Equals(request.Origin, StringComparison.OrdinalIgnoreCase))
            .Where(f => f.Destination.Equals(request.Destination, StringComparison.OrdinalIgnoreCase))
            .Where(f => f.DepartureDate == request.DepartureDate.Value)
            .Where(f => f.Status == FlightStatus.Scheduled)
            .Where(f => f.AvailableSeats >= request.PassengerCount)
            .ToList();

        if (request.MaxPrice.HasValue)
            filtered = filtered.Where(f => f.PricePerSeat <= request.MaxPrice.Value).ToList();

        // Sort
        filtered = request.Sort switch
        {
            SortOrder.PriceAsc     => filtered.OrderBy(f => f.PricePerSeat).ToList(),
            SortOrder.PriceDesc    => filtered.OrderByDescending(f => f.PricePerSeat).ToList(),
            SortOrder.DepartureAsc => filtered.OrderBy(f => f.DepartureTime).ToList(),
            _                      => filtered
        };

        if (!filtered.Any())
            return new SearchResult
            {
                Success = true,
                InfoMessage = "No flights found for the selected route and date.",
                Flights = filtered
            };

        return new SearchResult { Success = true, Flights = filtered };
    }

    // ── Helpers ─────────────────────────────────────────────────

    private static SearchResult Fail(string message) =>
        new() { Success = false, ErrorMessage = message };
}
