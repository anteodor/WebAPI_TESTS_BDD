Feature: Delete article in Conduit API

  Scenario: Delete existing article
    Given I am a registered Conduit user
    And I have created an article
    When I delete the article in Conduit
    Then the Conduit response status code should be 204
