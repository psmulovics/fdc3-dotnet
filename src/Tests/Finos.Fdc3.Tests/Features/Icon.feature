Feature: Icon
  Scenario: Icon with null src throws ArgumentNullException
    Then creating an Icon with null src should throw ArgumentNullException

  Scenario: Icon with default params has null properties
    Given "icon" is an Icon with src "http://example.com/icon.png"
    Then "{icon.Src}" is "http://example.com/icon.png"
    And "{icon.Size}" is null

  Scenario: Icon properties match constructor parameters
    Given "icon" is an Icon with src "http://example.com/icon.png" and size "32x32"
    Then "{icon.Src}" is "http://example.com/icon.png"
    And "{icon.Size}" is "32x32"
