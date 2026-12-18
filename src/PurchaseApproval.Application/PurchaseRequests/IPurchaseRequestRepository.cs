using PurchaseApproval.Domain;

namespace PurchaseApproval.Application.PurchaseRequests;

public interface IPurchaseRequestRepository
{
    Task AddAsync(
        PurchaseRequest request,
        CancellationToken cancellationToken);

    Task<PurchaseRequest?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseRequest>> ListByRequesterIdAsync(
        string requesterId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<PurchaseRequest>> ListPendingByApproverIdAsync(
        string approverId,
        CancellationToken cancellationToken);

    Task UpdateAsync(
        PurchaseRequest request,
        CancellationToken cancellationToken);
}