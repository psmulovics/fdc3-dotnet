Feature: Country
  Scenario: Country properties match constructor parameters
    Given "countryId" is a CountryID with ISOALPHA2 "isoalpha2" and ISOALPHA3 "isoalpha3"
    And "country" is a Country with countryId "{countryId}" and name "country"
    Then "{country.ID.ISOALPHA2}" is "isoalpha2"
    And "{country.ID.ISOALPHA3}" is "isoalpha3"
    And "{country.Name}" is "country"
    And "{country.Type}" equals ContextTypes.Country
