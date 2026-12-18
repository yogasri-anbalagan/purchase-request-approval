namespace PurchaseApproval.Domain;

public sealed class PurchaseRequest
{
    private readonly List<PurchaseRequestHistoryEntry> _history = new();

    public Guid Id { get; private set; }
    public string ItemName { get; private set; } = "";
    public decimal EstimatedCost { get; private set; }
    public string RequesterId { get; private set; } = "";
    public string ApproverId { get; private set; } = "";
    public PurchaseRequestStatus Status { get; private set; }
    public string? RejectionReason { get; private set; }

    public IReadOnlyCollection<PurchaseRequestHistoryEntry> History =>
        _history.AsReadOnly();

    private PurchaseRequest()
    {
    }

    public PurchaseRequest(
        string itemName,
        decimal estimatedCost,
        string requesterId,
        string approverId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(itemName);
        ArgumentException.ThrowIfNullOrWhiteSpace(requesterId);
        ArgumentException.ThrowIfNullOrWhiteSpace(approverId);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(estimatedCost);

        if (requesterId == approverId)
        {
            throw new ArgumentException(
                "A requester cannot be their own approver.", nameof(approverId));
        }

        Id = Guid.NewGuid();
        ItemName = itemName.Trim();
        EstimatedCost = estimatedCost;
        RequesterId = requesterId;
        ApproverId = approverId;
        Status = PurchaseRequestStatus.Draft;

        _history.Add(new PurchaseRequestHistoryEntry(
            Id,
            RequesterId,
            previousStatus: null,
            newStatus: PurchaseRequestStatus.Draft,
            occurredAtUtc: DateTimeOffset.UtcNow));
    }

    public void Submit(string actorId)
    {
        if (actorId != RequesterId)
        {
            throw new InvalidOperationException(
                "Only the requester can submit this request.");
        }

        if (Status != PurchaseRequestStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft requests can be submitted.");
        }

        ChangeStatus(PurchaseRequestStatus.Submitted, actorId);
    }

    public void Approve(string actorId)
    {
        EnsureCanDecide(actorId);
        ChangeStatus(PurchaseRequestStatus.Approved, actorId);
    }

    public void Reject(string actorId, string reason)
    {
        EnsureCanDecide(actorId);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);

        RejectionReason = reason.Trim();
        ChangeStatus(PurchaseRequestStatus.Rejected, actorId, RejectionReason);
    }

    private void ChangeStatus(
        PurchaseRequestStatus newStatus,
        string actorId,
        string? reason = null)
    {
        _history.Add(new PurchaseRequestHistoryEntry(
            Id,
            actorId,
            Status,
            newStatus,
            DateTimeOffset.UtcNow,
            reason));

        Status = newStatus;
    }

    private void EnsureCanDecide(string actorId)
    {
        if (actorId != ApproverId)
        {
            throw new InvalidOperationException(
                "Only the assigned approver can decide this request.");
        }

        if (Status != PurchaseRequestStatus.Submitted)
        {
            throw new InvalidOperationException(
                "Only submitted requests can be decided.");
        }
    }
}