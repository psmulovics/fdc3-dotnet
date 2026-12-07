Feature: InstrumentList
  Scenario: InstrumentList properties match constructor parameters
    Given "instrumentId" is an InstrumentID with ticker "TICKER"
    And "instrument" is an Instrument with instrumentId "{instrumentId}" and name "Instrument"
    And "instrumentList" is an InstrumentList with instruments containing "{instrument}" and name "InstrumentList"
    Then "{instrumentList.Instruments}" is not null
    And "{instrumentList.Name}" is "InstrumentList"
    And "{instrumentList.Type}" equals ContextTypes.InstrumentList
