Feature: IntentMetadata
  Scenario: IntentMetadata with null name throws ArgumentNullException
    Then creating an IntentMetadata with null name should throw ArgumentNullException

  Scenario: IntentMetadata with name matches properties
    Given "metadata" is an IntentMetadata with name "ViewChart"
    Then "{metadata.Name}" is "ViewChart"
    And "{metadata.DisplayName}" is null

  Scenario: IntentMetadata with name and displayName matches properties
    Given "metadata" is an IntentMetadata with name "ViewChart" and displayName "View Chart"
    Then "{metadata.Name}" is "ViewChart"
    And "{metadata.DisplayName}" is "View Chart"
