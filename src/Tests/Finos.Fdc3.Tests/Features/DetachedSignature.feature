Feature: DetachedSignature
  Scenario: DetachedSignature properties match constructor parameters
    Given "signature" is a DetachedSignature with protected "header" and signature "sig"
    Then "{signature.Protected}" is "header"
    And "{signature.Signature}" is "sig"

  Scenario: DetachedSignature with null protected throws ArgumentNullException
    Then creating a DetachedSignature with null protected should throw ArgumentNullException

  Scenario: DetachedSignature with null signature throws ArgumentNullException
    Then creating a DetachedSignature with null signature should throw ArgumentNullException

  Scenario: DetachedSignature with empty protected is valid
    Given "signature" is a DetachedSignature with protected "" and signature "sig"
    Then "{signature.Protected}" is ""

  Scenario: DetachedSignature with empty signature is valid
    Given "signature" is a DetachedSignature with protected "header" and signature ""
    Then "{signature.Signature}" is ""

  Scenario: DetachedSignature is read-only
    Then a DetachedSignature should have read-only properties
