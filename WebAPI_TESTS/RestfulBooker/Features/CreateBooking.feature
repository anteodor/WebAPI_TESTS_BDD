Feature: Booking creation
  Testing creation endpoint of Restful Booker API.

  Scenario: Create booking with valid data
    Given I have a valid booking payload
    When I send POST request to "/booking"
    Then the response status code should be 200
    And the response should contain "bookingid"


