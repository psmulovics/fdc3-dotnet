Feature: ContextMetadata
  Scenario: ContextMetadata required params match properties
    Given "appId" is an AppIdentifier with appId "testapp"
    And "metadata" is a ContextMetadata with appId "testapp"
    Then "{metadata.Source.AppId}" is "testapp"
    And "{metadata.Timestamp}" is not null
    And "{metadata.TraceId}" is not null

  Scenario: ContextMetadata with optional signature
    Given "appId" is an AppIdentifier with appId "testapp"
    And "signature" is a DetachedSignature with protected "header" and signature "sig"
    And "metadata" is a ContextMetadata with appId "testapp" and signature "{signature}"
    Then "{metadata.Signature}" is not null
    And "{metadata.AntiReplay}" is null
    And "{metadata.Custom}" is null
