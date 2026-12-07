Feature: TransactionResult
  Scenario: TransactionResult properties match constructor parameters
    Given "contactId" is a ContactID with email "email@test.com" and FDS_ID "fds_id"
    And "contact" is a Contact with contactId "{contactId}" and name "contact"
    And "transactionResult" is a TransactionResult with status "Created" and context "{contact}" and message "message"
    Then "{transactionResult.Status}" is "Created"
    And "{transactionResult.Message}" is "message"
    And "{transactionResult.Type}" equals ContextTypes.TransactionResult
