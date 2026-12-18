namespace PurchaseApproval.Application.PurchaseRequests.ListPendingApprovals;

public sealed class ListPendingApprovalsQueryHandler(
    IPurchaseRequestRepository repository)
{
    public async Task<IReadOnlyList<PendingApprovalListItem>> HandleAsync(
        ListPendingApprovalsQuery query,
        CancellationToken cancellationToken)
    {
        var requests = await repository.ListPendingByApproverIdAsync(
            query.ApproverId,
            cancellationToken);

        return requests
            .Select(request => new PendingApprovalListItem(
                request.Id,
                request.ItemName,
                request.EstimatedCost,
                request.RequesterId))
            .ToArray();
    }
}