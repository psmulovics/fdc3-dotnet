Feature: IChannel
  Scenario: IChannel AddContextListener invokes with null contextType
    Given I have a MockChannel
    When I add a null context listener to the channel
    Then the channel should have invoked AddContextListener
