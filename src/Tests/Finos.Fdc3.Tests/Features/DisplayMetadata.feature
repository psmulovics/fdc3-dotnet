Feature: DisplayMetadata
  Scenario: DisplayMetadata with no parameters has null properties
    Given "metadata" is a DisplayMetadata with no parameters
    Then "{metadata.Name}" is null
    And "{metadata.Color}" is null
    And "{metadata.Glyph}" is null

  Scenario: DisplayMetadata properties match constructor parameters
    Given "metadata" is a DisplayMetadata with name "MyApp" and color "blue" and glyph "📊"
    Then "{metadata.Name}" is "MyApp"
    And "{metadata.Color}" is "blue"
    And "{metadata.Glyph}" is "📊"
