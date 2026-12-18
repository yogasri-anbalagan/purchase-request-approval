using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PurchaseApproval.Domain;

namespace PurchaseApproval.Infrastructure.Persistence.Configurations;

public sealed class PurchaseRequestHistoryEntryConfiguration
    : IEntityTypeConfiguration<PurchaseRequestHistoryEntry>
{
    public void Configure(EntityTypeBuilder<PurchaseRequestHistoryEntry> builder)
    {
        builder.ToTable("PurchaseRequestHistoryEntries");

        builder.HasKey(entry => entry.Id);

        builder.Property(entry => entry.Id)
            .ValueGeneratedNever();

        builder.Property(entry => entry.ActorId)
            .IsRequired();

        builder.Property(entry => entry.PreviousStatus)
            .HasConversion<string>()
            .IsRequired(false);

        builder.Property(entry => entry.NewStatus)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(entry => entry.OccurredAtUtc)
            .IsRequired();

        builder.Property(entry => entry.Reason)
            .IsRequired(false);
    }
}