namespace PurchaseApproval.Application.PurchaseRequests.ListPendingApprovals;

public sealed record PendingApprovalListItem(
    Guid Id,
    string ItemName,
    decimal EstimatedCost,
    string RequesterId);