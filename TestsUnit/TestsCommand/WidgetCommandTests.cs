namespace TestsUnit.TestsCommand;

public class WidgetCommandTests
{
    private readonly IDbContextFactory<ManufacturerManagerContext> _factory;
    private readonly IWidgetCommandHandler _widgetCommandHandler;
    private readonly IWidgetQueryHandler _widgetQueryHandler;
    private readonly List<WidgetModel> _testWidgets = WidgetObjectFactory.GetTestWidgets();

    public WidgetCommandTests()
    {
        _factory = TestsUnitHelper.GetInMemoryFactory();
        _widgetCommandHandler = new WidgetCommandHandler(_factory);
        _widgetQueryHandler = new WidgetQueryHandler(_factory);
    }    

    [Fact]
    public async Task CreateWidget_CreatesWidget()
    {
        await using var _manufacturerManagerContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);
        var initialCount = _manufacturerManagerContext.Widgets.Count();

        await _widgetCommandHandler.CreateWidgetAsync(_testWidgets[0]);
        await _widgetCommandHandler.CreateWidgetAsync(_testWidgets[1]);

        _manufacturerManagerContext.Widgets.Count().Should().Be(initialCount + 2);
    }

    [Fact]
    public async Task DeleteWidget_DeletesWidget()
    {
        await using (var _manufacturerManagerContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            _manufacturerManagerContext.Widgets.Add(_testWidgets[0]);
            await _manufacturerManagerContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }
        
        var widgetId = _testWidgets[0].WidgetId;

        await _widgetCommandHandler.DeleteWidgetAsync(widgetId);

        var returnedWidget = await _widgetQueryHandler.GetWidgetAsync(widgetId);
        
        returnedWidget.Should().NotBeNull();
        returnedWidget.WidgetId.Should().Be(0);
        returnedWidget.Name.Should().BeNullOrEmpty();
    }

    [Fact]
    public async Task UpdateWidget_UpdatesWidget()
    {
        var widget = _testWidgets[1];
        var newWidgetName = "NewWidgeName";
        var newWidgetDescription = "New description";
        var newWidgetMarketingInformation = "New marketing information";

        await using (var seedContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            seedContext.Widgets.Add(widget);

            await seedContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        widget.Name = newWidgetName;
        widget.Description = newWidgetDescription;
        widget.MarketingInformation = newWidgetMarketingInformation;

        await _widgetCommandHandler.UpdateWidgetAsync(widget);

        await using var assertContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);

        var updatedWidget = await assertContext.Widgets
            .AsNoTracking()
            .SingleAsync(
                w => w.WidgetId == widget.WidgetId, TestContext.Current.CancellationToken);

        updatedWidget.Name.Should().Be(newWidgetName);
        updatedWidget.Description.Should().Be(newWidgetDescription);
        updatedWidget.MarketingInformation.Should().Be(newWidgetMarketingInformation);
    }

    [Fact]
    public async Task UpdateWidget_UpdatesLastUpdated()
    {
        var widget = _testWidgets[0];

        var originalDate = DateTime.Now.AddDays(-1);

        widget.LastUpdated = originalDate;

        await using (var seedContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            seedContext.Widgets.Add(widget);

            await seedContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        widget.Name = "Updated Widget";

        await _widgetCommandHandler.UpdateWidgetAsync(widget);

        await using var assertContext =
            await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);

        var updatedWidget = await assertContext.Widgets
            .AsNoTracking()
            .SingleAsync(w => w.WidgetId == widget.WidgetId, TestContext.Current.CancellationToken);

        updatedWidget.LastUpdated.Should().NotBeNull();

        updatedWidget.LastUpdated.Should().BeAfter(originalDate);
    }
}
