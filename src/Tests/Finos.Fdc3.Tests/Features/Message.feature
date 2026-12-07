Feature: Message
  Scenario: Message properties match constructor parameters
    Given "messageText" is a MessageText with textPlain "textplain" and textMarkdown "textmarkdown"
    And "message" is a Message with text "{messageText}"
    Then "{message.Text.TextPlain}" is "textplain"
    And "{message.Text.TextMarkdown}" is "textmarkdown"
    And "{message.Type}" equals ContextTypes.Message
