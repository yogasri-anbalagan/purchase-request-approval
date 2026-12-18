namespace PurchaseApproval.Application.PurchaseRequests.GetById;

public sealed record GetPurchaseRequestQuery(
    Guid PurchaseRequestId,
    string ActorId);