Feature: Create article in Conduit API

  Scenario: Create new article
    Given I am a registered Conduit user
    And I have a valid article payload
    When I create the article in Conduit
    Then the Conduit response status code should be 201
    And the Conduit response should contain "article"
