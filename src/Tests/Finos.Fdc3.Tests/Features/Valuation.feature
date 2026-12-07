Feature: Valuation
  Scenario: Valuation properties match constructor parameters
    Given "expiryTime" is now in ISO8601 format
    And "valuationTime" is now in ISO8601 format
    And "valuation" is a Valuation with CURRENCY_ISOCODE "AAA" and price 1 and value 2 and expiryTime "{expiryTime}" and valuationTime "{valuationTime}" and name "valuation"
    Then "{valuation.CURRENCY_ISOCODE}" is "AAA"
    And "{valuation.Price}" equals 1
    And "{valuation.Value}" equals 2
    And "{valuation.ExpiryTime}" is "{expiryTime}"
    And "{valuation.ValuationTime}" is "{valuationTime}"
    And "{valuation.Name}" is "valuation"
    And "{valuation.Type}" equals ContextTypes.Valuation
