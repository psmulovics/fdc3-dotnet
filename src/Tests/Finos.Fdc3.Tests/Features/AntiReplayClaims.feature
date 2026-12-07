Feature: AntiReplayClaims
  Scenario: AntiReplayClaims constructor properties match parameters
    Given "jti" is a new GUID
    And "claims" is an AntiReplayClaims with iat 1000000 and exp 2000000 and jti "{jti}"
    Then "{claims.Iat}" equals 1000000
    And "{claims.Exp}" equals 2000000
    And "{claims.Jti}" is "{jti}"

  Scenario: AntiReplayClaims with null jti throws ArgumentNullException
    Then creating an AntiReplayClaims with null jti should throw ArgumentNullException

  Scenario: AntiReplayClaims accepts various valid timestamps
    Given "jti" is a new GUID
    And "claims1" is an AntiReplayClaims with iat 0 and exp 1000000 and jti "{jti}"
    And "claims2" is an AntiReplayClaims with iat 1000000 and exp 2000000 and jti "{jti}"
    Then "{claims1.Iat}" equals 0
    And "{claims1.Exp}" equals 1000000
    And "{claims2.Iat}" equals 1000000
    And "{claims2.Exp}" equals 2000000

  Scenario: AntiReplayClaims properties are read-only
    Given "jti" is a new GUID
    And "claims" is an AntiReplayClaims with iat 1000000 and exp 2000000 and jti "{jti}"
    Then AntiReplayClaims should have read-only property Iat
    And AntiReplayClaims should have read-only property Exp
    And AntiReplayClaims should have read-only property Jti
