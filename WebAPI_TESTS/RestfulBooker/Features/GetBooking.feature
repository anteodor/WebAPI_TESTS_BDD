Feature: Get booking
  Verify that created booking can be retrieved.

  Scenario: Retrieve existing booking
    Given a booking exists
    When I send GET request to the booking by id
    Then the response status code should be 200
    And the response should contain "firstname"

