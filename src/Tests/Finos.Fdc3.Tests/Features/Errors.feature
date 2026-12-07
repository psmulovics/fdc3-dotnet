Feature: Errors Constants
  Scenario: OpenError constants have correct values
    Then OpenError.AppNotFound is "AppNotFound"
    And OpenError.ErrorOnLaunch is "ErrorOnLaunch"
    And OpenError.AppTimeout is "AppTimeout"
    And OpenError.ResolverUnavailable is "ResolverUnavailable"
    And OpenError.MalformedContext is "MalformedContext"
    And OpenError.TargetAppUnavailable is "TargetAppUnavailable"

  Scenario: ResolveError constants have correct values
    Then ResolveError.NoAppsFound is "NoAppsFound"
    And ResolveError.ResolverUnavailable is "ResolverUnavailable"
    And ResolveError.ResolverTimeout is "ResolverTimeout"
    And ResolveError.UserCancelledResolution is "UserCancelledResolution"
    And ResolveError.TargetAppUnavailable is "TargetAppUnavailable"
    And ResolveError.TargetInstanceUnavailable is "TargetInstanceUnavailable"
    And ResolveError.IntentDeliveryFailed is "IntentDeliveryFailed"
    And ResolveError.MalformedContext is "MalformedContext"
    And ResolveError.IntentHandlerRejected is "IntentHandlerRejected"

  Scenario: ResultError constants have correct values
    Then ResultError.NoResultReturned is "NoResultReturned"
    And ResultError.IntentHandlerRejected is "IntentHandlerRejected"

  Scenario: ChannelError constants have correct values
    Then ChannelError.NoChannelFound is "NoChannelFound"
    And ChannelError.AccessDenied is "AccessDenied"
    And ChannelError.CreationFailed is "CreationFailed"
    And ChannelError.MalformedContext is "MalformedContext"
    And ChannelError.ClearContextNotSupported is "ClearContextNotSupported"

  Scenario: CloseError constants have correct values
    Then CloseError.ErrorOnClose is "ErrorOnClose"
    And CloseError.ApiTimeout is "ApiTimeout"
