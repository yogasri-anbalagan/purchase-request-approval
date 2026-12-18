namespace PurchaseApproval.Application.PurchaseRequests.Submit;

public sealed record SubmitPurchaseRequestCommand(
    Guid PurchaseRequestId,
    string ActorId);