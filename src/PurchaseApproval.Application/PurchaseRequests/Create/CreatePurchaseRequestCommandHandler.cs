using PurchaseApproval.Domain;

namespace PurchaseApproval.Application.PurchaseRequests.Create;

public sealed class CreatePurchaseRequestCommandHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<Guid> HandleAsync(
        CreatePurchaseRequestCommand command,
        CancellationToken cancellationToken)
    {
        var request = new PurchaseRequest(
            command.ItemName,
            command.EstimatedCost,
            command.RequesterId,
            command.ApproverId);

        await repository.AddAsync(request, cancellationToken);

        return request.Id;
    }
}