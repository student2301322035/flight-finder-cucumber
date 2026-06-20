# language: en
Feature: Flight Search
  As a user of the Flight Finder system
  I want to search for available flights
  So that I can find and book suitable flights for my travel needs

  Background:
    Given the flight database contains the following flights:
      | FlightNumber | Origin | Destination | DepartureDate | DepartureTime | AvailableSeats | PricePerSeat | Status    |
      | FF101        | SOF    | LHR         | 2026-07-15    | 08:00         | 150            | 199.99       | Scheduled |
      | FF202        | SOF    | CDG         | 2026-07-15    | 10:30         | 200            | 149.99       | Scheduled |
      | FF303        | SOF    | LHR         | 2026-07-15    | 18:45         | 100            | 249.99       | Scheduled |
      | FF404        | SOF    | AMS         | 2026-07-15    | 12:00         | 180            | 179.99       | Scheduled |
      | FF505        | LHR    | SOF         | 2026-07-20    | 14:00         | 120            | 189.99       | Scheduled |
      | FF606        | SOF    | LHR         | 2026-07-16    | 09:00         | 0              | 199.99       | Scheduled |
      | FF707        | SOF    | BCN         | 2026-07-15    | 11:00         | 90             | 129.99       | Cancelled |

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 1 — Positive: Basic search returns matching scheduled flights
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Guest searches for available flights between two cities
    Given I am a guest user
    When I search for flights from "SOF" to "LHR" on "2026-07-15" for 1 passenger
    Then the search should succeed
    And I should see 2 available flights
    And the results should include flight "FF101"
    And the results should include flight "FF303"

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 2 — Positive: Results are sorted by price ascending
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Search results are sorted by price in ascending order
    Given I am a registered user with email "ivan@example.com"
    When I search for flights from "SOF" to "LHR" on "2026-07-15" for 1 passenger
    And I apply sorting by "PRICE_ASC"
    Then the search should succeed
    And the first result should be flight "FF101" with price 199.99
    And the second result should be flight "FF303" with price 249.99

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 3 — Positive: Multi-passenger search respects seat availability
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Search for flights with enough seats for multiple passengers
    Given I am a registered user with email "maria@example.com"
    When I search for flights from "SOF" to "LHR" on "2026-07-15" for 120 passengers
    Then the search should succeed
    And I should see 1 available flights
    And the results should include flight "FF101"
    And the results should not include flight "FF303"

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 4 — Negative: No flights found for a given route
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Search returns empty results when no flights exist for the route
    Given I am a guest user
    When I search for flights from "SOF" to "JFK" on "2026-07-15" for 1 passenger
    Then the search should succeed
    And I should see 0 available flights
    And I should receive the info message "No flights found for the selected route and date."

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 5 — Negative: Search fails when origin airport is missing
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Search fails when origin airport is not provided
    Given I am a guest user
    When I search for flights from "" to "LHR" on "2026-07-15" for 1 passenger
    Then the search should fail with error "Origin airport is required."

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 6 — Negative: Search fails when departure date is in the past
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Search fails when departure date is in the past
    Given I am a guest user
    When I search for flights from "SOF" to "LHR" on "2020-01-01" for 1 passenger
    Then the search should fail with error "Departure date cannot be in the past."

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 7 — Negative: Cancelled flights are excluded from results
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Cancelled flights do not appear in search results
    Given I am a guest user
    When I search for flights from "SOF" to "BCN" on "2026-07-15" for 1 passenger
    Then the search should succeed
    And I should see 0 available flights
    And the results should not include flight "FF707"

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 8 — Negative: Fully booked flights are excluded
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Fully booked flights are not shown in search results
    Given I am a guest user
    When I search for flights from "SOF" to "LHR" on "2026-07-16" for 1 passenger
    Then the search should succeed
    And I should see 0 available flights
    And the results should not include flight "FF606"

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 9 — Positive: Price filter limits results correctly
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Registered user filters search results by maximum price
    Given I am a registered user with email "peter@example.com"
    When I search for flights from "SOF" to "LHR" on "2026-07-15" for 1 passenger
    And I apply a maximum price filter of 220.00
    Then the search should succeed
    And I should see 1 available flights
    And the results should include flight "FF101"
    And the results should not include flight "FF303"

  # ─────────────────────────────────────────────────────────────────────────
  # SCENARIO 10 — Negative: Invalid passenger count is rejected
  # ─────────────────────────────────────────────────────────────────────────
  Scenario: Search fails when passenger count is zero
    Given I am a guest user
    When I search for flights from "SOF" to "LHR" on "2026-07-15" for 0 passengers
    Then the search should fail with error "Passenger count must be at least 1."
