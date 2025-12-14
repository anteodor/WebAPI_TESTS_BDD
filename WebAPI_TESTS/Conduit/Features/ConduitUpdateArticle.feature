Feature: Update article in Conduit API

  Scenario: Update existing article
    Given I am a registered Conduit user
    And I have created an article
    When I update the article title in Conduit
    Then the Conduit response status code should be 200
    And the Conduit response should contain "updated-title"
