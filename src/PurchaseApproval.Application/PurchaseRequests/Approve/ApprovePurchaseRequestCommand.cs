namespace PurchaseApproval.Application.PurchaseRequests.Approve;

public sealed record ApprovePurchaseRequestCommand(
    Guid PurchaseRequestId,
    string ActorId);