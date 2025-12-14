Feature: Delete booking
  Verify that existing booking can be deleted.

  Scenario: Delete existing booking
    Given a booking exists
    And I am authenticated
    When I send DELETE request to the booking by id
    Then the response status code should be 201
