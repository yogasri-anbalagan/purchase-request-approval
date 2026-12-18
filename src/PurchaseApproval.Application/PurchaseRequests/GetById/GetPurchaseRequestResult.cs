using PurchaseApproval.Domain;

namespace PurchaseApproval.Application.PurchaseRequests.GetById;

public sealed record GetPurchaseRequestResult(
    Guid Id,
    string ItemName,
    decimal EstimatedCost,
    string RequesterId,
    string ApproverId,
    PurchaseRequestStatus Status,
    string? RejectionReason,
    IReadOnlyList<PurchaseRequestHistoryItem> History);