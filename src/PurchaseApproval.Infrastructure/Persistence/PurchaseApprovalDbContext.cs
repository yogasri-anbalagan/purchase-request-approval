using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PurchaseApproval.Domain;

namespace PurchaseApproval.Infrastructure.Persistence;

public sealed class PurchaseApprovalDbContext(
    DbContextOptions<PurchaseApprovalDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<PurchaseRequest> PurchaseRequests => Set<PurchaseRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(PurchaseApprovalDbContext).Assembly);
    }
}