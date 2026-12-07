Feature: InstanceMetadata
  Scenario: InstanceMetadata empty constructor creates empty instance
    Given "metadata" is an empty InstanceMetadata
    Then "{metadata}" should have count 0
    And InstanceMetadata implements IDictionary<string, object>

  Scenario: InstanceMetadata constructor with dictionary
    Given "metadata" is an InstanceMetadata with dictionary containing windowId "window123" and processId 12345
    Then "{metadata}" should have count 2
    And "{metadata[windowId]}" is "window123"
    And "{metadata[processId]}" is 12345

  Scenario: InstanceMetadata constructor with null
    Given "metadata" is an InstanceMetadata with null
    Then "{metadata}" should have count 0

  Scenario: InstanceMetadata dictionary interface add items
    Given "metadata" is an empty InstanceMetadata
    When I add windowId "window123" to metadata
    And I add processId 12345 to metadata
    Then "{metadata}" should have count 2
    And "{metadata[windowId]}" is "window123"
    And "{metadata[processId]}" is 12345

  Scenario: InstanceMetadata dictionary interface remove items
    Given "metadata" is an InstanceMetadata with dictionary containing windowId "window123" and processId 12345
    When I remove processId from metadata
    Then "{metadata}" should have count 1
    And "{metadata}" should contain key windowId
    And "{metadata}" should not contain key processId

  Scenario: InstanceMetadata preserves types
    Given "metadata" is an InstanceMetadata with mixed types
    Then "{metadata[stringValue]}" is "test"
    And "{metadata[intValue]}" is 42
    And "{metadata[doubleValue]}" is 3.14
    And "{metadata[boolValue]}" is True
