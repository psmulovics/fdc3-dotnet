Feature: ImplementationMetadata
  Scenario: ImplementationMetadata with null fdc3Version throws ArgumentNullException
    Then creating an ImplementationMetadata with null fdc3Version should throw ArgumentNullException

  Scenario: ImplementationMetadata with null provider throws ArgumentNullException
    Then creating an ImplementationMetadata with null provider should throw ArgumentNullException

  Scenario: ImplementationMetadata with null providerVersion throws ArgumentNullException
    Then creating an ImplementationMetadata with null providerVersion should throw ArgumentNullException

  Scenario: ImplementationMetadata with null optionalFeatures throws ArgumentNullException
    Then creating an ImplementationMetadata with null optionalFeatures should throw ArgumentNullException

  Scenario: ImplementationMetadata with null appMetadata throws ArgumentNullException
    Then creating an ImplementationMetadata with null appMetadata should throw ArgumentNullException

  Scenario: ImplementationMetadata properties match constructor parameters
    Given "appMetadata" is an AppMetadata with appId "testapp"
    And "metadata" is an ImplementationMetadata with fdc3Version "2.0" and provider "TestProvider" and providerVersion "1.0" and appId "testapp"
    Then "{metadata.Fdc3Version}" is "2.0"
    And "{metadata.Provider}" is "TestProvider"
    And "{metadata.ProviderVersion}" is "1.0"
