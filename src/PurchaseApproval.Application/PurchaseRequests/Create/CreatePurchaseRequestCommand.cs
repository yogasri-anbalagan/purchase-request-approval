namespace PurchaseApproval.Application.PurchaseRequests.Create;

public sealed record CreatePurchaseRequestCommand(
    string ItemName,
    decimal EstimatedCost,
    string RequesterId,
    string ApproverId);