namespace PurchaseApproval.Application.PurchaseRequests.Approve;

public sealed class ApprovePurchaseRequestCommandHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<bool> HandleAsync(
        ApprovePurchaseRequestCommand command,
        CancellationToken cancellationToken)
    {
        var request = await repository.GetByIdAsync(
            command.PurchaseRequestId,
            cancellationToken);

        if (request is null)
        {
            return false;
        }

        request.Approve(command.ActorId);

        await repository.UpdateAsync(request, cancellationToken);

        return true;
    }
}