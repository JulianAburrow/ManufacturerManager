namespace MMUserInterface.Components.Pages;

public partial class LoginDisplay
{
    private void SignOut()
    {
        Navigation.NavigateTo(
            "MicrosoftIdentity/Account/SignOut?postLogoutRedirectUri=/",
            forceLoad: true);
    }        
}