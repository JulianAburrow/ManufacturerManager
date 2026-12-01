using UglyToad.PdfPig.Fonts.TrueType.Names;

namespace MMUserInterface.Components.Pages.Widgets;

public partial class Create
{
    protected override async Task OnInitializedAsync()
    {
        WidgetStatuses = await WidgetStatusQueryHandler.GetWidgetStatusesAsync();
        WidgetStatuses.Insert(0, new()
        {
            StatusId = SharedValues.PleaseSelectValue,
            StatusName = SharedValues.PleaseSelectText,
        });
        WidgetDisplayModel.StatusId = SharedValues.PleaseSelectValue;
        Colours = await ColourHandler.GetColoursAsync();
        ColourJustifications = await ColourJustificationHandler.GetColourJustificationsAsync();
        Manufacturers = await ManufacturerHandler.GetManufacturersAsync();
        Manufacturers.Insert(0, new()
        {
            ManufacturerId = SharedValues.PleaseSelectValue,
            Name = SharedValues.PleaseSelectText,
        });
        WidgetDisplayModel.ManufacturerId = SharedValues.PleaseSelectValue;
        Colours.Insert(0, new()
        {
            ColourId = SharedValues.NoneValue,
            Name = SharedValues.NoneText,
        });
        WidgetDisplayModel.ColourId = SharedValues.PleaseSelectValue;
        ColourJustifications.Insert(0, new()
        {
            ColourJustificationId = SharedValues.NoneValue,
            Justification = SharedValues.NoneText,
        });
        WidgetDisplayModel.ColourJustificationId = SharedValues.PleaseSelectValue;

        MainLayout.SetHeaderValue("Create Widget");

        _isLoaded = true;
    }

    protected override void OnInitialized()
    {
        MainLayout.SetBreadcrumbs(
        [
            GetHomeBreadcrumbItem(),
            GetWidgetHomeBreadcrumbItem(),
            GetCustomBreadcrumbItem(CreateTextForBreadcrumb),
        ]);
    }

    private async Task CreateWidgetAsync()
    {
        OkToProceed = !ColourJustificationMissingWhenRequired(WidgetDisplayModel);

        if (!OkToProceed)
        {
            IsColourJustificationError = true;
            return;
        }

        CopyDisplayModelToModel();

        var actionSuccessful = await CrudWithErrorHandlingHelper.ExecuteWithErrorHandling(
            async () => await WidgetCommandHandler.CreateWidgetAsync(WidgetModel),
            $"Widget {WidgetModel.Name} successfully created.",
            $"An error occurred creating Widget {WidgetModel.Name}. Please try again."
        );

        if (actionSuccessful)
            NavigationManager.NavigateTo("/widgets/index");
    }
}
