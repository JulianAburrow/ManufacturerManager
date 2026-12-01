using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddMudServices();
builder.Services.ConfigureSqlConnections(configuration);
builder.Services.AddDependencies(configuration);

builder.Services
    .AddAuthentication(OpenIdConnectDefaults.AuthenticationScheme)
    .AddMicrosoftIdentityWebApp(options =>
    {
        configuration.Bind("AzureAd", options);

        options.SignedOutRedirectUri = "/";
    });

builder.Services.AddControllersWithViews()
    .AddMicrosoftIdentityUI();                     // sign-in / sign-out endpoints

builder.Services.AddAuthorization(options =>
{
    //options.FallbackPolicy = options.DefaultPolicy; // require login everywhere
});

builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

// ... static files, exception handler, HSTS as before ...

app.MapGet("/documents/{category}/{filename}", (HttpContext context, string category, string filename) =>
{
    // ... unchanged ...
}).RequireAuthorization();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers();                               // needed for the sign-in endpoints

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();