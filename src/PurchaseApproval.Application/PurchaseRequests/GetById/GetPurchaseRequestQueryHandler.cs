namespace PurchaseApproval.Application.PurchaseRequests.GetById;

public sealed class GetPurchaseRequestQueryHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<GetPurchaseRequestResult?> HandleAsync(
        GetPurchaseRequestQuery query,
        CancellationToken cancellationToken)
    {
        var request = await repository.GetByIdAsync(
            query.PurchaseRequestId,
            cancellationToken);

        if (request is null)
        {
            return null;
        }

        var canView = query.ActorId == request.RequesterId ||
                      query.ActorId == request.ApproverId;

        if (!canView)
        {
            return null;
        }

        var history = request.History
            .OrderBy(entry => entry.OccurredAtUtc)
            .Select(entry => new PurchaseRequestHistoryItem(
                entry.ActorId,
                entry.PreviousStatus,
                entry.NewStatus,
                entry.OccurredAtUtc,
                entry.Reason))
            .ToArray();

        return new GetPurchaseRequestResult(
            request.Id,
            request.ItemName,
            request.EstimatedCost,
            request.RequesterId,
            request.ApproverId,
            request.Status,
            request.RejectionReason,
            history);
    }
}