namespace MMUserInterface.Components.Pages.Admin.AdhocQueries;

public partial class View
{
    protected override async Task OnInitializedAsync()
    {
        AdhocQueryModel = await AdhocQueryQueryHandler.GetAdhocQueryAsync(AdhocQueryId);

        if (AdhocQueryModel.AdhocQueryId == 0)
        {
            MainLayout.SetHeaderValue(AdhocQueryNotFoundMessage);
            _entityNotFound = true;
            return;
        }

        MainLayout.SetHeaderValue("View Ad hoc Query");

        _isLoaded = true;
    }

    protected override void OnInitialized()
    {
        MainLayout.SetBreadcrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetAdhocQueryHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem(ViewTextForBreadcrumb),
        ]);
    }

    private async Task CopySql()
    {
        try
        {
            await JS.InvokeVoidAsync("navigator.clipboard.writeText", AdhocQueryModel.SqlReturned);
            Snackbar.Add("SQL copied to clipboard", Severity.Success);
        }
        catch
        {
            Snackbar.Add("SQL could not be copied to clipboard", Severity.Error);
        }
    }
}