namespace MMUserInterface.Components.Pages.Widgets;

public partial class View
{
    protected override async Task OnInitializedAsync()
    {
        WidgetModel = await WidgetQueryHandler.GetWidgetAsync(WidgetId);

        if (WidgetModel.WidgetId == 0)
        {
            MainLayout.SetHeaderValue(WidgetNotFoundMessage);
            _entityNotFound = true;
            return;
        }

        MainLayout.SetHeaderValue("View Widget");
        
        _isLoaded = true;
    }

    protected override void OnInitialized()
    {
        MainLayout.SetBreadcrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetWidgetHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem(ViewTextForBreadcrumb),
        ]);
    }

    private async Task CopyMarketingInformation()
    {
        try
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", WidgetModel.MarketingInformation);
            Snackbar.Add("Marketing Information copied to clipboard", Severity.Success);
        }
        catch
        {
            Snackbar.Add("Marketing Information could not be copied to clipboard", Severity.Error);
        }
    }
}
