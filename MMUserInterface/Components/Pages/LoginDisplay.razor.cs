namespace MMUserInterface.Components.Pages;

public partial class LoginDisplay
{
    private void SignOut()
    {
        Navigation.NavigateTo("signout", forceLoad: true);
    }
}