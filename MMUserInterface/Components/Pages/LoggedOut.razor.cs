namespace MMUserInterface.Components.Pages;

public partial class LoggedOut
{
    [Inject] private NavigationManager Navigation { get; set; } = default!;
    protected override void OnInitialized()
    {
        Navigation.NavigateTo("/");
    }
}
