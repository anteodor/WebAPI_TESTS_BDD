Feature: Get article from Conduit API

  Scenario: Get article by slug
    Given I am a registered Conduit user
    And I have created an article
    When I get this article by slug from Conduit
    Then the Conduit response status code should be 200
    And the Conduit response should contain "title"
