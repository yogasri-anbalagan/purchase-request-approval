using Microsoft.AspNetCore.Antiforgery;
using PurchaseApproval.Development;
using PurchaseApproval.Components;
using PurchaseApproval.Application;
using PurchaseApproval.Infrastructure;
using Microsoft.AspNetCore.Identity;
using PurchaseApproval.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("PurchaseApproval")
    ?? throw new InvalidOperationException(
        "The PurchaseApproval connection string is missing.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services
    .AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<PurchaseApprovalDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/login";
});

builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await using var scope = app.Services.CreateAsyncScope();
    await DemoAccountSeeder.SeedAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapPost("/auth/logout", async (
    HttpContext context,
    IAntiforgery antiforgery,
    SignInManager<IdentityUser> signInManager) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
    {
        return Results.BadRequest("The sign-out form expired. Open it again.");
    }

    await signInManager.SignOutAsync();
    return Results.LocalRedirect("/login");
})
.RequireAuthorization();

app.MapPost("/auth/login", async (
    HttpContext context,
    IAntiforgery antiforgery,
    SignInManager<IdentityUser> signInManager) =>
{
    if (!await antiforgery.IsRequestValidAsync(context))
    {
        return Results.BadRequest("The sign-in form expired. Reopen the sign-in page.");
    }

    var form = await context.Request.ReadFormAsync(context.RequestAborted);
    var username = form["username"].ToString().Trim();
    var password = form["password"].ToString();

    if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
    {
        return Results.LocalRedirect("/login?failed=true");
    }

    var result = await signInManager.PasswordSignInAsync(
        username,
        password,
        isPersistent: false,
        lockoutOnFailure: true);

    return Results.LocalRedirect(result.Succeeded ? "/" : "/login?failed=true");
})
.AllowAnonymous();

app.Run();
