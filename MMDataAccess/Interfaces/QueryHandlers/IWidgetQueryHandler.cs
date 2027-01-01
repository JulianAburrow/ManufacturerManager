namespace MMDataAccess.Interfaces.QueryHandlers;

public interface IWidgetQueryHandler
{
    Task<WidgetModel> GetWidgetAsync(int widgetId);

    Task<List<WidgetSummary>> GetWidgetsAsync();

    Task<List<WidgetModel>> GetWidgetsForManufacturerAsync(int manufacturerId);
}
