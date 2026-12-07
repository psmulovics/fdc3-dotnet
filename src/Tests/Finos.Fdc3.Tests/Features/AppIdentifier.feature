Feature: AppIdentifier
  Scenario: AppIdentifier with appId property matches parameter
    Given "appIdentifier" is an AppIdentifier with appId "myapp"
    Then "{appIdentifier.AppId}" is "myapp"
    And "{appIdentifier.InstanceId}" is null

  Scenario: AppIdentifier with appId and instanceId matches parameters
    Given "appIdentifier" is an AppIdentifier with appId "myapp" and instanceId "instance123"
    Then "{appIdentifier.AppId}" is "myapp"
    And "{appIdentifier.InstanceId}" is "instance123"

  Scenario: AppIdentifier with null appId throws ArgumentNullException
    Then creating an AppIdentifier with null appId should throw ArgumentNullException
