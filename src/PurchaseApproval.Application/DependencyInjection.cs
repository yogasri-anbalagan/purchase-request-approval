using Microsoft.Extensions.DependencyInjection;
using PurchaseApproval.Application.PurchaseRequests.Approve;
using PurchaseApproval.Application.PurchaseRequests.Create;
using PurchaseApproval.Application.PurchaseRequests.Reject;
using PurchaseApproval.Application.PurchaseRequests.Submit;
using PurchaseApproval.Application.PurchaseRequests.GetById;
using PurchaseApproval.Application.PurchaseRequests.ListMine;
using PurchaseApproval.Application.PurchaseRequests.ListPendingApprovals;

namespace PurchaseApproval.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<CreatePurchaseRequestCommandHandler>();
        services.AddScoped<SubmitPurchaseRequestCommandHandler>();
        services.AddScoped<ApprovePurchaseRequestCommandHandler>();
        services.AddScoped<RejectPurchaseRequestCommandHandler>();
        services.AddScoped<GetPurchaseRequestQueryHandler>();
        services.AddScoped<ListMyPurchaseRequestsQueryHandler>();
        services.AddScoped<ListPendingApprovalsQueryHandler>();

        return services;
    }
}   