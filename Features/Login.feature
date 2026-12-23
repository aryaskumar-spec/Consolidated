Feature: Login
  As a registered user
  I want to log in to the application
  So that I can access the dashboard

  Scenario: Login with valid credentials
    Given I am on the login page
    When I log in with valid credentials
    Then I should be redirected to the dashboard
