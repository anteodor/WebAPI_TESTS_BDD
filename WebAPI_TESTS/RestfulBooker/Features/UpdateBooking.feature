Feature: Update booking
  Verify a booking can be updated.

  Scenario: Update existing booking using PUT
    Given a booking exists
    And I am authenticated
    When I send PUT request to update the booking
    Then the response status code should be 200
    And the response should contain "firstname"
    And the response should contain "updated"
