Feature: AppIntent
  Scenario: AppIntent with null intent throws ArgumentNullException
    Then creating an AppIntent with null intent should throw ArgumentNullException

  Scenario: AppIntent with null apps throws ArgumentNullException
    Then creating an AppIntent with null apps should throw ArgumentNullException

  Scenario: AppIntent properties match constructor parameters
    Given "apps" is an array containing an AppMetadata with appId "testapp"
    And "intent" is an IntentMetadata with name "ViewChart" and displayName "View Chart"
    And "appIntent" is an AppIntent with intent "{intent}" and apps "{apps}"
    Then "{appIntent.Intent.Name}" is "ViewChart"
    And "{appIntent.Intent.DisplayName}" is "View Chart"
    And the number of apps in "{appIntent.Apps}" is 1
