using PurchaseApproval.Domain;

namespace PurchaseApproval.Application.PurchaseRequests.GetById;

public sealed record PurchaseRequestHistoryItem(
    string ActorId,
    PurchaseRequestStatus? PreviousStatus,
    PurchaseRequestStatus NewStatus,
    DateTimeOffset OccurredAtUtc,
    string? Reason);