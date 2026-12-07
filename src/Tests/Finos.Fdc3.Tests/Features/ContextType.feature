Feature: ContextType
  Scenario: Nothing returns Nothing instance
    Given "nothing" is ContextType.Nothing
    Then "{nothing}" is not null
    And "{nothing.Type}" is "fdc3.nothing"
