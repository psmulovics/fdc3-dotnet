Feature: Fdc3Event
  Scenario: Fdc3Event properties match constructor parameters
    Given "details" is a Fdc3ChannelChangedEventDetails with currentChannelId "channelid"
    And "event" is an Fdc3Event with type "type" and details "{details}"
    Then "{event.Type}" is "type"
    And "{event.Details}" is not null

  Scenario: Fdc3Event with null details
    Given "event" is an Fdc3Event with type "type" and null details
    Then "{event.Type}" is "type"
    And "{event.Details}" is null

  Scenario: Fdc3ChannelChangedEventDetails properties match parameters
    Given "details" is a Fdc3ChannelChangedEventDetails with currentChannelId "channelid"
    Then "{details.CurrentChannelId}" is "channelid"

  Scenario: Fdc3ChannelChangedEventDetails with null currentChannelId
    Given "details" is a Fdc3ChannelChangedEventDetails with currentChannelId null
    Then "{details.CurrentChannelId}" is null

  Scenario: Fdc3ChannelChangedEvent properties match parameters
    Given "event" is an Fdc3ChannelChangedEvent with currentChannelId "channelid"
    Then "{event.Type}" equals Fdc3EventType.UserChannelChanged
    And "{event.Details}" is not null

  Scenario: Fdc3ChannelChangedEvent with null currentChannelId
    Given "event" is an Fdc3ChannelChangedEvent with currentChannelId null
    Then "{event.Type}" equals Fdc3EventType.UserChannelChanged
    And "{event.Details}" is not null

  Scenario: Fdc3PrivateChannelEventDetails properties match parameters
    Given "details" is a Fdc3PrivateChannelEventDetails with contextType "contexttype"
    Then "{details.ContextType}" is "contexttype"

  Scenario: Fdc3PrivateChannelEventDetails with null contextType
    Given "details" is a Fdc3PrivateChannelEventDetails with contextType null
    Then "{details.ContextType}" is null

  Scenario: Fdc3PrivateChannelAddContextListenerEvent properties
    Given "event" is a Fdc3PrivateChannelAddContextListenerEvent with contextType "contextType"
    Then "{event.Type}" equals Fdc3PrivateChannelEventType.AddContextListener
    And "{event.Details}" is not null

  Scenario: Fdc3PrivateChannelUnsubscribeListenerEvent properties
    Given "event" is a Fdc3PrivateChannelUnsubscribeListenerEvent with contextType "contextType"
    Then "{event.Type}" equals Fdc3PrivateChannelEventType.Unsubscribe
    And "{event.Details}" is not null

  Scenario: Fdc3PrivateChannelDisconnectEvent properties
    Given "event" is a Fdc3PrivateChannelDisconnectEvent
    Then "{event.Type}" equals Fdc3PrivateChannelEventType.Disconnect
    And "{event.Details}" is null

  Scenario: Fdc3ContextClearedEvent properties
    Given "event" is a Fdc3ContextClearedEvent with channelId "channelId" and contextType "contextType"
    Then "{event.Type}" equals Fdc3EventType.ContextCleared
    And "{event.Details}" is not null

  Scenario: Fdc3ContextClearedEvent without parameters
    Given "event" is a Fdc3ContextClearedEvent without parameters
    Then "{event.Type}" equals Fdc3EventType.ContextCleared
    And "{event.Details}" is not null

  Scenario: Fdc3EventType has constants
    Then Fdc3EventType.UserChannelChanged is "userChannelChanged"
    And Fdc3EventType.ContextCleared is "contextCleared"
