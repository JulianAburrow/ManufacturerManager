using MMBusinessLayer.Models;

namespace MMUserInterface.Shared.Components;

public partial class ManufacturerCreateUpdateComponent : IDisposable
{

    [Parameter] public ManufacturerDisplayModel ManufacturerDisplayModel { get; set; } = null!;

    [Parameter] public List<ManufacturerStatusModel> ManufacturerStatuses { get; set; } = null!;

    [Inject] private ISnackbar Snackbar { get; set; } = default!;

    [Inject] private IMarketingContentService MarketingContentService { get; set; } = default!;

    private bool IsGenerating;

    private CancellationTokenSource? _cts;

    private string? MessageToDisplay = null;

    private async Task GenerateMarketingInformationAsync()
    {
        if (IsGenerating)
            return;

        MessageToDisplay = null;

        if (string.IsNullOrWhiteSpace(ManufacturerDisplayModel.Name)
            || string.IsNullOrWhiteSpace(ManufacturerDisplayModel.Description))
        {
            MessageToDisplay = "Cannot generate Marketing Information without a Name and Description.";
            return;
        }

        using var cts = new CancellationTokenSource();
        _cts = cts;

        try
        {
            IsGenerating = true;

            var manufactuerMarketingRequest = new ManufacturerMarketingRequest
            {
                Name = ManufacturerDisplayModel.Name,
                Description = ManufacturerDisplayModel.Description,
                ManufacturerId = ManufacturerDisplayModel.ManufacturerId
            };

            var marketingInformation =
                await MarketingContentService.GenerateManufacturerMarketingAsync(
                    manufactuerMarketingRequest,
                    cts.Token);

            if (string.IsNullOrWhiteSpace(marketingInformation))
            {
                throw new InvalidOperationException(
                    "The AI servicereturned an empty response.");
            }

            if (marketingInformation.StartsWith(
                "REFUSAL:",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    marketingInformation["REFUSAL:".Length..].Trim());
            }

            ManufacturerDisplayModel.MarketingInformation = marketingInformation;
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