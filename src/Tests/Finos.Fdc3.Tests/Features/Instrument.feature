Feature: Instrument
  Scenario: Instrument properties match constructor parameters
    Given "instrumentId" is an InstrumentID with ticker "AAPL"
    And "instrument" is an Instrument with instrumentId "{instrumentId}"
    Then "{instrument.ID.Ticker}" is "AAPL"
    And "{instrument.Type}" equals ContextTypes.Instrument
