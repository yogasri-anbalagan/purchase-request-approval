namespace PurchaseApproval.Application.PurchaseRequests.Reject;

public sealed class RejectPurchaseRequestCommandHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<bool> HandleAsync(
        RejectPurchaseRequestCommand command,
        CancellationToken cancellationToken)
    {
        var request = await repository.GetByIdAsync(
            command.PurchaseRequestId,
            cancellationToken);

        if (request is null)
        {
            return false;
        }

        request.Reject(command.ActorId, command.Reason);

        await repository.UpdateAsync(request, cancellationToken);

        return true;
    }
}