namespace PurchaseApproval.Domain;

public sealed class PurchaseRequestHistoryEntry
{
    public Guid Id { get; private set; }
    public Guid PurchaseRequestId { get; private set; }
    public string ActorId { get; private set; } = "";
    public PurchaseRequestStatus? PreviousStatus { get; private set; }
    public PurchaseRequestStatus NewStatus { get; private set; }
    public DateTimeOffset OccurredAtUtc { get; private set; }
    public string? Reason { get; private set; }

    private PurchaseRequestHistoryEntry()
    {
    }

    internal PurchaseRequestHistoryEntry(
        Guid purchaseRequestId,
        string actorId,
        PurchaseRequestStatus? previousStatus,
        PurchaseRequestStatus newStatus,
        DateTimeOffset occurredAtUtc,
        string? reason = null)
    {
        Id = Guid.NewGuid();
        PurchaseRequestId = purchaseRequestId;
        ActorId = actorId;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        OccurredAtUtc = occurredAtUtc.ToUniversalTime();
        Reason = reason;
    }
}