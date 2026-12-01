using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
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

builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

app.MapGet("/documents/{category}/{filename}", (HttpContext context, string category, string filename) =>
{
    var safeCategory = Path.GetFileName(category);
    var safeFilename = Path.GetFileName(Uri.UnescapeDataString(filename));
    var env = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
    var path = Path.Combine(env.ContentRootPath, "Documents", safeCategory, safeFilename);

    if (!System.IO.File.Exists(path))
        return Results.NotFound();

    context.Response.Headers.Append("Content-Disposition", $"inline; filename=\"{safeFilename}\"");
    return Results.File(path, "application/pdf");
});

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapControllers(); // needed for the sign-in endpoints

app.MapGet("/signout", () => Results.SignOut(
    new AuthenticationProperties { RedirectUri = "/" },
    [CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme]));

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();