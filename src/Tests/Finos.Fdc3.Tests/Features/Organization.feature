Feature: Organization
  Scenario: Organization properties match constructor parameters
    Given "orgId" is an OrganizationID with FDS_ID "fdc_id" and LEI "lei" and PERMID "permid"
    And "organization" is an Organization with orgId "{orgId}" and name "organization"
    Then "{organization.ID.FDS_ID}" is "fdc_id"
    And "{organization.ID.LEI}" is "lei"
    And "{organization.ID.PERMID}" is "permid"
    And "{organization.Name}" is "organization"
    And "{organization.Type}" equals ContextTypes.Organization
