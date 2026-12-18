using NUnit.Framework;
using PurchaseApproval.Domain;
using Reqnroll;

namespace PurchaseApproval.Domain.Tests.StepDefinitions;

[Binding]
public sealed class PurchaseRequestApprovalSteps
{
    private PurchaseRequest _request = null!;
    private InvalidOperationException? _approvalError;

    [Given("""^a submitted purchase request assigned to "([^"]+)"$""")]
    public void GivenASubmittedPurchaseRequest(string approverId)
    {
        const string requesterId = "demo-employee";

        _request = new PurchaseRequest(
            "USB-C dock", 100.00m, requesterId, approverId);

        _request.Submit(requesterId);
    }

    [When("""^"([^"]+)" approves the request$""")]
    public void WhenTheManagerApproves(string actorId)
    {
        _request.Approve(actorId);
    }

    [When("""^"([^"]+)" attempts to approve the request$""")]
    public void WhenAnotherManagerAttemptsApproval(string actorId)
    {
        _approvalError = Assert.Throws<InvalidOperationException>(
            () => _request.Approve(actorId));
    }

    [When("""^"([^"]+)" rejects the request with reason "([^"]+)"$""")]
    public void WhenTheManagerRejects(string actorId, string reason)
    {
        _request.Reject(actorId, reason);
    }

    [Then("""^the request status is "([^"]+)"$""")]
    public void ThenTheRequestStatusIs(string status)
    {
        Assert.That(
            _request.Status,
            Is.EqualTo(Enum.Parse<PurchaseRequestStatus>(status)));
    }

    [Then("""^the history contains an approval by "([^"]+)"$""")]
    public void ThenTheHistoryContainsAnApproval(string actorId)
    {
        var approval = _request.History.Single(
            entry => entry.NewStatus == PurchaseRequestStatus.Approved);

        Assert.That(approval.ActorId, Is.EqualTo(actorId));
        Assert.That(approval.PreviousStatus, Is.EqualTo(PurchaseRequestStatus.Submitted));
    }

    [Then("^the approval is refused$")]
    public void ThenTheApprovalIsRefused()
    {
        Assert.That(
            _approvalError?.Message,
            Is.EqualTo("Only the assigned approver can decide this request."));
    }

    [Then("^no approval history entry is added$")]
    public void ThenNoApprovalHistoryEntryIsAdded()
    {
        Assert.That(
            _request.History.Select(entry => entry.NewStatus),
            Is.EqualTo(new[]
            {
                PurchaseRequestStatus.Draft,
                PurchaseRequestStatus.Submitted
            }));
    }

    [Then("""^the history records the rejection reason "([^"]+)"$""")]
    public void ThenTheHistoryRecordsTheRejectionReason(string reason)
    {
        var rejection = _request.History.Single(
            entry => entry.NewStatus == PurchaseRequestStatus.Rejected);

        Assert.That(rejection.Reason, Is.EqualTo(reason));
        Assert.That(_request.RejectionReason, Is.EqualTo(reason));
    }
}