using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PurchaseApproval.Application.PurchaseRequests;
using PurchaseApproval.Infrastructure.Persistence;
using PurchaseApproval.Infrastructure.Persistence.Repositories;

namespace PurchaseApproval.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<PurchaseApprovalDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IPurchaseRequestRepository, PurchaseRequestRepository>();

        return services;
    }
}