Feature: ContextWithMetadata
  Scenario: ContextWithMetadata properties match constructor parameters
    Given "appId" is an AppIdentifier with appId "testapp"
    And "metadata" is a ContextMetadata with appId "testapp"
    And "contextWithMetadata" is a ContextWithMetadata with metadata "{metadata}"
    Then "{contextWithMetadata.Context}" is not null
    And "{contextWithMetadata.Metadata}" is not null

  Scenario: ContextWithMetadata with null context throws ArgumentNullException
    Then creating a ContextWithMetadata with null context should throw ArgumentNullException

  Scenario: ContextWithMetadata with null metadata throws ArgumentNullException
    Then creating a ContextWithMetadata with null metadata should throw ArgumentNullException

  Scenario: ContextWithMetadata implements interface
    Given "appId" is an AppIdentifier with appId "testapp"
    And "metadata" is a ContextMetadata with appId "testapp"
    Then ContextWithMetadata should implement IContextWithMetadata

  Scenario: ContextWithMetadata properties are read-only
    Then ContextWithMetadata should have read-only properties
