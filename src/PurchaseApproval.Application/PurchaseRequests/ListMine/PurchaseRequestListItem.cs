using PurchaseApproval.Domain;

namespace PurchaseApproval.Application.PurchaseRequests.ListMine;

public sealed record PurchaseRequestListItem(
    Guid Id,
    string ItemName,
    decimal EstimatedCost,
    PurchaseRequestStatus Status);