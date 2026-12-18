namespace PurchaseApproval.Application.PurchaseRequests.Submit;

public sealed class SubmitPurchaseRequestCommandHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<bool> HandleAsync(
        SubmitPurchaseRequestCommand command,
        CancellationToken cancellationToken)
    {
        var request = await repository.GetByIdAsync(
            command.PurchaseRequestId,
            cancellationToken);

        if (request is null)
        {
            return false;
        }

        request.Submit(command.ActorId);

        await repository.UpdateAsync(request, cancellationToken);

        return true;
    }
}