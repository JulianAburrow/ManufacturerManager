using MMBusinessLayer.Models;

namespace MMUserInterface.Shared.Components;

public partial class WidgetCreateUpdateComponent : IDisposable
{
    [Inject] private IManufacturerQueryHandler ManufacturerHandler { get; set; } = default!;

    [Inject] private IMarketingContentService MarketingContentService { get; set; } = default!;

    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    [Parameter] public WidgetDisplayModel WidgetDisplayModel { get; set; } = null!; 

    [Parameter] public List<WidgetStatusModel> WidgetStatuses { get; set; } = null!;

    [Parameter] public List<ColourModel> Colours { get; set; } = null!;

    [Parameter] public List<ColourJustificationModel> ColourJustifications { get; set; } = null!;

    [Parameter] public List<ManufacturerSummary> Manufacturers { get; set; } = null!;
    
    private string? MessageToDisplay = null;

    private bool ManufacturerIsInactive;

    private bool IsGenerating;

    private CancellationTokenSource? _cts;

    protected override async Task OnInitializedAsync()
    {
        await SetWidgetStatusId();
    }

    protected async Task SetWidgetStatusId()
    {
        if (WidgetDisplayModel.ManufacturerId == SharedValues.PleaseSelectValue)
        {
            WidgetDisplayModel.StatusId = SharedValues.PleaseSelectValue;
            ManufacturerIsInactive = false;
            return;
        }
        var manufacturerStatusId = await ManufacturerHandler.GetManufacturerStatusByManufacturerId(WidgetDisplayModel.ManufacturerId);
        ManufacturerIsInactive = manufacturerStatusId == (int)ManufacturerStatusEnum.Inactive;
        WidgetDisplayModel.StatusId = ManufacturerIsInactive
            ? (int)WidgetStatusEnum.Inactive
            : WidgetDisplayModel.StatusId;
    }

    private async Task GenerateMarketingInformationAsync()
    {
        if (IsGenerating)
            return;

        MessageToDisplay = null;

        var chosenManufacturerName = Manufacturers.FirstOrDefault(
            m => m.ManufacturerId == WidgetDisplayModel.ManufacturerId
        )?.Name ?? string.Empty;

        if (string.IsNullOrWhiteSpace(WidgetDisplayModel.Name)
            || string.IsNullOrWhiteSpace(WidgetDisplayModel.Description)
            || string.IsNullOrWhiteSpace(chosenManufacturerName)
            || WidgetDisplayModel.ManufacturerId == SharedValues.PleaseSelectValue)
        {
            MessageToDisplay =
                "Cannot generate Marketing Information without a Widget name, Manufacturer and Description.";

            return;
        }

        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            IsGenerating = true;

            var widgetMarketingRequest = new WidgetMarketingRequest
            {
                Name = WidgetDisplayModel.Name,
                ManufacturerName = chosenManufacturerName,
                Description = WidgetDisplayModel.Description
            };

            var marketingInformation =
                await MarketingContentService.GenerateWidgetMarketingAsync(
                    widgetMarketingRequest,
                    cts.Token);

            if (string.IsNullOrWhiteSpace(marketingInformation))
            {
                throw new InvalidOperationException(
                    "The AI service returned an empty response.");
            }

            if (marketingInformation.StartsWith(
                "REFUSAL:",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    marketingInformation["REFUSAL:".Length..].Trim());
            }

            WidgetDisplayModel.MarketingInformation = marketingInformation;
        }
        catch (OperationCanceledException)
        {
            MessageToDisplay = "Operation cancelled by user.";
        }
        catch (Exception ex)
        {
            MessageToDisplay =
                $"Unable to generate marketing information: {ex.Message}.";
        }
        finally
        {
            IsGenerating = false;

            if (ReferenceEquals(_cts, cts))
            {
                _cts = null;
            }
        }
    }

    protected void OnCancelClicked()
    {
        _cts?.Cancel();
    }

    public void Dispose()
    {
        _cts?.Cancel();
    }
}