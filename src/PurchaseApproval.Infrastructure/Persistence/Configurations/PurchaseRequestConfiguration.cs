using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PurchaseApproval.Domain;

namespace PurchaseApproval.Infrastructure.Persistence.Configurations;

public sealed class PurchaseRequestConfiguration
    : IEntityTypeConfiguration<PurchaseRequest>
{
    public void Configure(EntityTypeBuilder<PurchaseRequest> builder)
    {
        builder.ToTable("PurchaseRequests");

        builder.HasKey(request => request.Id);

        builder.Property(request => request.ItemName)
            .IsRequired();

        builder.Property(request => request.EstimatedCost)
            .IsRequired();

        builder.Property(request => request.RequesterId)
            .IsRequired();

        builder.Property(request => request.ApproverId)
            .IsRequired();

        builder.Property(request => request.Status)
            .HasConversion<string>()
            .IsRequired()
            .IsConcurrencyToken();

        builder.Property(request => request.RejectionReason)
            .IsRequired(false);

        builder.HasMany(request => request.History)
            .WithOne()
            .HasForeignKey(entry => entry.PurchaseRequestId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Navigation(request => request.History)
            .HasField("_history")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}