namespace PurchaseApproval.Application.PurchaseRequests.ListMine;

public sealed class ListMyPurchaseRequestsQueryHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<IReadOnlyList<PurchaseRequestListItem>> HandleAsync(
        ListMyPurchaseRequestsQuery query,
        CancellationToken cancellationToken)
    {
        var requests = await repository.ListByRequesterIdAsync(
            query.RequesterId,
            cancellationToken);

        return requests
            .Select(request => new PurchaseRequestListItem(
                request.Id,
                request.ItemName,
                request.EstimatedCost,
                request.Status))
            .ToArray();
    }
}