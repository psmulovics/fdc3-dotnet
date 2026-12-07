Feature: Image
  Scenario: Image with null src throws ArgumentNullException
    Then creating an Image with null src should throw ArgumentNullException

  Scenario: Image with default params has null properties
    Given "image" is an Image with src "http://example.com/image.png"
    Then "{image.Src}" is "http://example.com/image.png"
    And "{image.Size}" is null

  Scenario: Image properties match constructor parameters
    Given "image" is an Image with src "http://example.com/image.png" and size "1024x768"
    Then "{image.Src}" is "http://example.com/image.png"
    And "{image.Size}" is "1024x768"
