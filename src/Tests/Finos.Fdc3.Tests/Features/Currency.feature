Feature: Currency
  Scenario: Currency properties match constructor parameters
    Given "currencyId" is a CurrencyID with CURRENCY_ISOCODE "AAA"
    And "currency" is a Currency with currencyId "{currencyId}" and name "currency"
    Then "{currency.ID.CURRENCY_ISOCODE}" is "AAA"
    And "{currency.Name}" is "currency"
    And "{currency.Type}" equals ContextTypes.Currency
