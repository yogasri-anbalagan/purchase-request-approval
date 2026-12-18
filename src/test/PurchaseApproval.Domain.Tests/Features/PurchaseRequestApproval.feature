Feature: Purchase request approval

  Background:
    Given a submitted purchase request assigned to "demo-manager"

  Scenario: The assigned manager approves the request
    When "demo-manager" approves the request
    Then the request status is "Approved"
    And the history contains an approval by "demo-manager"

  Scenario: A different manager cannot approve the request
    When "another-manager" attempts to approve the request
    Then the approval is refused
    And the request status is "Submitted"
    And no approval history entry is added

  Scenario: The assigned manager rejects the request with a reason
    When "demo-manager" rejects the request with reason "Use the existing equipment first."
    Then the request status is "Rejected"
    And the history records the rejection reason "Use the existing equipment first."