Feature: Contact
  Scenario: Contact properties match constructor parameters
    Given "contactId" is a ContactID with email "email@test.com" and FDS_ID "fds_id"
    And "contact" is a Contact with contactId "{contactId}" and name "contact"
    Then "{contact.ID.Email}" is "email@test.com"
    And "{contact.ID.FDS_ID}" is "fds_id"
    And "{contact.Name}" is "contact"
    And "{contact.Type}" equals ContextTypes.Contact
