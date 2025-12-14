Feature: User registration in Conduit API
  A new user should be able to register and receive a token.

  Scenario: Register new user
    When I register a new Conduit user
    Then the Conduit response status code should be 201
    And the Conduit token should be saved
