using MMBusinessLayer.Models;

namespace MMBusinessLayer.Interfaces;

public interface IMarketingContentService
{
    Task<string> GenerateManufacturerMarketingAsync(ManufacturerMarketingRequest request, CancellationToken cancellationToken = default);

    Task<string> GenerateWidgetMarketingAsync(WidgetMarketingRequest request, CancellationToken cancellationToken = default);
}
