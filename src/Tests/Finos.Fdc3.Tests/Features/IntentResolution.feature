Feature: IntentResolution
  Scenario: IntentResolution with null version has null Version property
    Given "appMetadata" is an AppMetadata with appId "testapp"
    And "resolution" is an IntentResolution with appId "testapp" and intent "ViewChart"
    Then "{resolution.Version}" is null

  Scenario: IntentResolution properties match constructor parameters
    Given "appMetadata" is an AppMetadata with appId "testapp"
    And "resolution" is an IntentResolution with appId "testapp", intent "ViewChart", and version "1.0.0"
    Then "{resolution.Source.AppId}" is "testapp"
    And "{resolution.Intent}" is "ViewChart"
    And "{resolution.Version}" is "1.0.0"

