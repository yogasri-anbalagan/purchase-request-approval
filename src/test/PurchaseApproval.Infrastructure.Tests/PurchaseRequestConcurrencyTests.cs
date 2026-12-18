using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using PurchaseApproval.Domain;
using PurchaseApproval.Infrastructure.Persistence;
using PurchaseApproval.Infrastructure.Persistence.Repositories;

namespace PurchaseApproval.Infrastructure.Tests;

public sealed class PurchaseRequestConcurrencyTests
{
    [Test]
    public async Task StaleRejectionDoesNotOverwriteApprovalOrAddHistory()
    {
        const string requesterId = "demo-employee";
        const string approverId = "demo-manager";
        var cancellationToken = CancellationToken.None;

        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync(cancellationToken);

        var options = new DbContextOptionsBuilder<PurchaseApprovalDbContext>()
            .UseSqlite(connection)
            .Options;

        var request = new PurchaseRequest(
            "Office Laptop", 2300.00m, requesterId, approverId);
        request.Submit(requesterId);

        await using (var setupContext = new PurchaseApprovalDbContext(options))
        {
            await setupContext.Database.EnsureCreatedAsync(cancellationToken);

            var repository = new PurchaseRequestRepository(setupContext);
            await repository.AddAsync(request, cancellationToken);
        }

        await using var approvalContext = new PurchaseApprovalDbContext(options);
        await using var rejectionContext = new PurchaseApprovalDbContext(options);

        var approvalRepository = new PurchaseRequestRepository(approvalContext);
        var rejectionRepository = new PurchaseRequestRepository(rejectionContext);

        var approvalCopy = await approvalRepository.GetByIdAsync(
            request.Id, cancellationToken)
            ?? throw new InvalidOperationException("The approval copy was not loaded.");

        var rejectionCopy = await rejectionRepository.GetByIdAsync(
            request.Id, cancellationToken)
            ?? throw new InvalidOperationException("The rejection copy was not loaded.");

        approvalCopy.Approve(approverId);
        await approvalRepository.UpdateAsync(approvalCopy, cancellationToken);

        rejectionCopy.Reject(approverId, "Use the existing equipment first.");

        var error = Assert.ThrowsAsync<InvalidOperationException>(
            () => rejectionRepository.UpdateAsync(rejectionCopy, cancellationToken));

        Assert.That(error?.InnerException, Is.TypeOf<DbUpdateConcurrencyException>());

        await using var verificationContext = new PurchaseApprovalDbContext(options);
        var verificationRepository = new PurchaseRequestRepository(verificationContext);

        var savedRequest = await verificationRepository.GetByIdAsync(
            request.Id, cancellationToken)
            ?? throw new InvalidOperationException("The saved request was not found.");

        Assert.That(savedRequest.Status, Is.EqualTo(PurchaseRequestStatus.Approved));
        Assert.That(savedRequest.RejectionReason, Is.Null);
        Assert.That(
            savedRequest.History.Select(entry => entry.NewStatus),
            Is.EquivalentTo(new[]
            {
                PurchaseRequestStatus.Draft,
                PurchaseRequestStatus.Submitted,
                PurchaseRequestStatus.Approved
            }));
    }
}