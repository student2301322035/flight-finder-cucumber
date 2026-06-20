using System;
using System.Collections.Generic;
using System.Linq;
using FlightFinder.BDD.Models;
using FlightFinder.BDD.Services;
using NUnit.Framework;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace FlightFinder.BDD.StepDefinitions;

[Binding]
public class FlightSearchSteps
{
    // ── Shared state for one scenario ────────────────────────────────────

    private readonly FlightSearchService _service = new();
    private SearchRequest _request = new();
    private SearchResult _result   = new();
    private string _currentUserEmail = string.Empty; // empty = guest

    // ── Background ───────────────────────────────────────────────────────

    [Given(@"the flight database contains the following flights:")]
    public void GivenTheDatabaseContainsFlights(Table table)
    {
        _service.ClearDatabase();

        foreach (var row in table.Rows)
        {
            var flight = new Flight
            {
                FlightNumber   = row["FlightNumber"],
                Origin         = row["Origin"],
                Destination    = row["Destination"],
                DepartureDate  = DateOnly.Parse(row["DepartureDate"]),
                DepartureTime  = TimeOnly.Parse(row["DepartureTime"]),
                TotalSeats     = int.Parse(row["AvailableSeats"]),
                AvailableSeats = int.Parse(row["AvailableSeats"]),
                PricePerSeat   = decimal.Parse(row["PricePerSeat"],
                                    System.Globalization.CultureInfo.InvariantCulture),
                Status         = Enum.Parse<FlightStatus>(row["Status"])
            };
            _service.SeedFlight(flight);
        }
    }

    // ── User context ─────────────────────────────────────────────────────

    [Given(@"I am a guest user")]
    public void GivenIAmAGuestUser()
    {
        _currentUserEmail = string.Empty; // unauthenticated
    }

    [Given(@"I am a registered user with email ""(.*)""")]
    public void GivenIAmARegisteredUserWithEmail(string email)
    {
        _currentUserEmail = email;
    }

    // ── Search actions ───────────────────────────────────────────────────

    [When(@"I search for flights from ""(.*)"" to ""(.*)"" on ""(.*)"" for (\d+) passengers?")]
    public void WhenISearchForFlights(string origin, string destination, string date, int passengers)
    {
        _request = new SearchRequest
        {
            Origin         = origin,
            Destination    = destination,
            DepartureDate  = date == "" ? null : DateOnly.Parse(date),
            PassengerCount = passengers,
            Sort           = SortOrder.PriceAsc  // default
        };
        _result = _service.Search(_request);
    }

    [When(@"I apply sorting by ""(.*)""")]
    public void WhenIApplySortingBy(string sortKey)
    {
        _request.Sort = sortKey.ToUpperInvariant() switch
        {
            "PRICE_ASC"      => SortOrder.PriceAsc,
            "PRICE_DESC"     => SortOrder.PriceDesc,
            "DEPARTURE_ASC"  => SortOrder.DepartureAsc,
            _                => SortOrder.PriceAsc
        };
        // Re-run search with updated sort
        _result = _service.Search(_request);
    }

    [When(@"I apply a maximum price filter of (.*)")]
    public void WhenIApplyMaxPriceFilter(decimal maxPrice)
    {
        _request.MaxPrice = maxPrice;
        _result = _service.Search(_request);
    }

    // ── Assertions — success / failure ───────────────────────────────────

    [Then(@"the search should succeed")]
    public void ThenTheSearchShouldSucceed()
    {
        Assert.That(_result.Success, Is.True,
            $"Expected search to succeed but got error: {_result.ErrorMessage}");
    }

    [Then(@"the search should fail with error ""(.*)""")]
    public void ThenTheSearchShouldFailWithError(string expectedError)
    {
        Assert.That(_result.Success, Is.False,
            "Expected search to fail but it succeeded.");
        Assert.That(_result.ErrorMessage, Is.EqualTo(expectedError),
            $"Wrong error message. Expected: '{expectedError}', Got: '{_result.ErrorMessage}'");
    }

    // ── Assertions — result count ─────────────────────────────────────────

    [Then(@"I should see (\d+) available flights?")]
    public void ThenIShouldSeeNFlights(int expectedCount)
    {
        Assert.That(_result.Flights.Count, Is.EqualTo(expectedCount),
            $"Expected {expectedCount} flight(s) but found {_result.Flights.Count}. " +
            $"Flights: {string.Join(", ", _result.Flights.Select(f => f.FlightNumber))}");
    }

    // ── Assertions — specific flights in results ──────────────────────────

    [Then(@"the results should include flight ""(.*)""")]
    public void ThenResultsShouldIncludeFlight(string flightNumber)
    {
        var found = _result.Flights.Any(f =>
            f.FlightNumber.Equals(flightNumber, StringComparison.OrdinalIgnoreCase));
        Assert.That(found, Is.True,
            $"Expected flight '{flightNumber}' in results but it was not found. " +
            $"Actual flights: {string.Join(", ", _result.Flights.Select(f => f.FlightNumber))}");
    }

    [Then(@"the results should not include flight ""(.*)""")]
    public void ThenResultsShouldNotIncludeFlight(string flightNumber)
    {
        var found = _result.Flights.Any(f =>
            f.FlightNumber.Equals(flightNumber, StringComparison.OrdinalIgnoreCase));
        Assert.That(found, Is.False,
            $"Expected flight '{flightNumber}' to be excluded but it appeared in results.");
    }

    // ── Assertions — ordering ─────────────────────────────────────────────

    [Then(@"the first result should be flight ""(.*)"" with price (.*)")]
    public void ThenFirstResultShouldBeFlight(string flightNumber, decimal price)
    {
        Assert.That(_result.Flights, Is.Not.Empty, "No flights in results.");
        var first = _result.Flights[0];
        Assert.That(first.FlightNumber, Is.EqualTo(flightNumber),
            $"Expected first flight to be '{flightNumber}' but was '{first.FlightNumber}'.");
        Assert.That(first.PricePerSeat, Is.EqualTo(price),
            $"Expected price {price} but was {first.PricePerSeat}.");
    }

    [Then(@"the second result should be flight ""(.*)"" with price (.*)")]
    public void ThenSecondResultShouldBeFlight(string flightNumber, decimal price)
    {
        Assert.That(_result.Flights.Count, Is.GreaterThanOrEqualTo(2), "Less than 2 flights in results.");
        var second = _result.Flights[1];
        Assert.That(second.FlightNumber, Is.EqualTo(flightNumber),
            $"Expected second flight to be '{flightNumber}' but was '{second.FlightNumber}'.");
        Assert.That(second.PricePerSeat, Is.EqualTo(price),
            $"Expected price {price} but was {second.PricePerSeat}.");
    }

    // ── Assertions — info messages ────────────────────────────────────────

    [Then(@"I should receive the info message ""(.*)""")]
    public void ThenIShouldReceiveInfoMessage(string expectedMessage)
    {
        Assert.That(_result.InfoMessage, Is.EqualTo(expectedMessage),
            $"Expected info message '{expectedMessage}' but got '{_result.InfoMessage}'.");
    }
}
