using Microsoft.EntityFrameworkCore;
using PurchaseApproval.Application.PurchaseRequests;
using PurchaseApproval.Domain;

namespace PurchaseApproval.Infrastructure.Persistence.Repositories;

public sealed class PurchaseRequestRepository(
    PurchaseApprovalDbContext dbContext) : IPurchaseRequestRepository
{
    public async Task AddAsync(
        PurchaseRequest request,
        CancellationToken cancellationToken)
    {
        dbContext.PurchaseRequests.Add(request);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public Task<PurchaseRequest?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return dbContext.PurchaseRequests
            .Include(request => request.History)
            .SingleOrDefaultAsync(
                request => request.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseRequest>> ListByRequesterIdAsync(
        string requesterId,
        CancellationToken cancellationToken)
    {
        return await dbContext.PurchaseRequests
            .AsNoTracking()
            .Where(request => request.RequesterId == requesterId)
            .OrderBy(request => request.ItemName)
            .ThenBy(request => request.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<PurchaseRequest>> ListPendingByApproverIdAsync(
        string approverId,
        CancellationToken cancellationToken)
    {
        return await dbContext.PurchaseRequests
            .AsNoTracking()
            .Where(request => request.ApproverId == approverId &&
                            request.Status == PurchaseRequestStatus.Submitted)
            .OrderBy(request => request.ItemName)
            .ThenBy(request => request.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        PurchaseRequest request,
        CancellationToken cancellationToken)
    {
        if (dbContext.Entry(request).State == EntityState.Detached)
        {
            throw new InvalidOperationException(
                "Load the purchase request before updating it.");
        }

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException exception)
        {
            throw new InvalidOperationException(
                "This purchase request changed while you were reviewing it. Refresh and try again.",
                exception);
        }
    }
}