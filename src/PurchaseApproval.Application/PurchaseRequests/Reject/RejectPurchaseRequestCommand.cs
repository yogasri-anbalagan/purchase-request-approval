namespace PurchaseApproval.Application.PurchaseRequests.Reject;

public sealed record RejectPurchaseRequestCommand(
    Guid PurchaseRequestId,
    string ActorId,
    string Reason);