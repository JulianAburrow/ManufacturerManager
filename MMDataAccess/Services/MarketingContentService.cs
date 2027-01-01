using MMBusinessLayer.Enums;
using MMBusinessLayer.Helpers;
using MMBusinessLayer.Interfaces;
using System.Text;

namespace MMDataAccess.Services;

public class MarketingContentService(IWidgetQueryHandler widgetQueryHandler, ILlmClient aiService) : IMarketingContentService
{
    public async Task<string> GenerateManufacturerMarketingAsync(
        ManufacturerMarketingRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Manufacturer name is required.", nameof(request.Name));

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Description is required.", nameof(request.Description));

        var widgets = new List<WidgetModel>();

        if (request.ManufacturerId > 0)
        {
            widgets = await widgetQueryHandler.GetWidgetsForManufacturerAsync(request.ManufacturerId);
        }

        var prompt = PromptHelper.Load(PromptEnum.ManufacturerPrompt);

        prompt = prompt.Replace("{{ManufacturerName}}", request.Name);
        prompt = prompt.Replace("{{ManufacturerDescription}}", request.Description);

        var sb = new StringBuilder();
        if (widgets.Count > 0)
        {
            foreach (var widget in widgets)
            {
                sb.AppendLine($"Product: {widget.Name}");
                if (!string.IsNullOrWhiteSpace(widget.Description))
                {
                    sb.AppendLine(widget.Description);
                }
                sb.AppendLine();
            }
        }

        prompt = prompt.Replace("{{WidgetInformation}}",
                            widgets.Count > 0
                                ? sb.ToString()
                                : "No product information is currently available.");

        return await aiService.GenerateAsync(prompt, cancellationToken);
    }

    public async Task<string> GenerateWidgetMarketingAsync(
        WidgetMarketingRequest request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Widget name is required.", nameof(request.Name));

        if (string.IsNullOrWhiteSpace(request.ManufacturerName))
            throw new ArgumentException("Manufacturer name is required.", nameof(request.ManufacturerName));

        if (string.IsNullOrWhiteSpace(request.Description))
            throw new ArgumentException("Widget description is required.", nameof(request.Description));

        var prompt = PromptHelper.Load(PromptEnum.WidgetPrompt);

        prompt = prompt.Replace("{{WidgetName}}", request.Name);
        prompt = prompt.Replace("{{WidgetDescription}}", request.Description);
        prompt = prompt.Replace("{{ManufacturerName}}", request.ManufacturerName);

        return await aiService.GenerateAsync(prompt, cancellationToken);
    }
}
