namespace MMUserInterface.Components.Pages;

public partial class RedirectToLogin
{
    protected override void OnInitialized()
    {
        Navigation.NavigateTo($"MicrosoftIdentity/Account/SignIn?redirectUri={Uri.EscapeDataString(Navigation.Uri)}", forceLoad: true);
    }
}