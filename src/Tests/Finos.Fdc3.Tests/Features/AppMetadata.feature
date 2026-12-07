Feature: AppMetadata
  Scenario: AppMetadata with default parameters matches expected properties
    Given "appMetadata" is an AppMetadata with appId "testapp"
    Then "{appMetadata.AppId}" is "testapp"
    And "{appMetadata.Name}" is null
    And "{appMetadata.Version}" is null

  Scenario: AppMetadata with all parameters matches constructor
    Given "appMetadata" is an AppMetadata with appId "myapp" and name "My Application" and version "2.0.0"
    Then "{appMetadata.AppId}" is "myapp"
    And "{appMetadata.Name}" is "My Application"
    And "{appMetadata.Version}" is "2.0.0"

  Scenario: AppMetadata with null appId throws ArgumentNullException
    Then creating an AppMetadata with null appId should throw ArgumentNullException
