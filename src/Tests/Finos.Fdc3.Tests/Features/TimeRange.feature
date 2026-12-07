Feature: TimeRange
  Scenario: TimeRange properties match constructor parameters
    Given "startTime" is now in ISO8601 format
    And "endTime" is now in ISO8601 format
    And "timeRange" is a TimeRange with startTime "{startTime}" and endTime "{endTime}" and name "timerange"
    Then "{timeRange.StartTime}" is "{startTime}"
    And "{timeRange.EndTime}" is "{endTime}"
    And "{timeRange.Name}" is "timerange"
    And "{timeRange.Type}" equals ContextTypes.TimeRange
