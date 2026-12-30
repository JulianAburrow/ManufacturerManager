using Microsoft.IdentityModel.Tokens;

namespace TestsUnit.TestsCommand;

public class ManufacturerCommandTests
{
    private readonly IDbContextFactory<ManufacturerManagerContext> _factory;
    private readonly IManufacturerCommandHandler _manufacturerCommandHandler;
    private readonly IManufacturerQueryHandler _manufacturerQueryHandler;
    private readonly List<ManufacturerModel> _testManufacturers = ManufacturerObjectFactory.GetTestManufacturers();

    public ManufacturerCommandTests()
    {
        _factory = TestsUnitHelper.GetInMemoryFactory();
        _manufacturerCommandHandler = new ManufacturerCommandHandler(_factory);
        _manufacturerQueryHandler = new ManufacturerQueryHandler(_factory);
    }

    [Fact]
    public async Task CreateManufacturer_CreatesManufacturer()
    {
        await using var _manufacturerManagerContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);
        var initialCount = _manufacturerManagerContext.Manufacturers.Count();

        await _manufacturerCommandHandler.CreateManufacturerAsync(_testManufacturers[0]);
        await _manufacturerCommandHandler.CreateManufacturerAsync(_testManufacturers[1]);
        await _manufacturerCommandHandler.CreateManufacturerAsync(_testManufacturers[2]);
        await _manufacturerCommandHandler.CreateManufacturerAsync(_testManufacturers[3]);

        _manufacturerManagerContext.Manufacturers.Count().Should().Be(initialCount + 4);
    }

    [Fact]
    public async Task DeleteManufacturer_DeletesManufacturer()
    {
        await using (var _manufacturerManagerContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            _manufacturerManagerContext.Manufacturers.Add(_testManufacturers[0]);
            await _manufacturerManagerContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        var manufacturerId = _testManufacturers[0].ManufacturerId;
        await _manufacturerCommandHandler.DeleteManufacturerAsync(manufacturerId);

        var returnedManufacturer = await _manufacturerQueryHandler.GetManufacturerAsync(manufacturerId);

        returnedManufacturer.Should().NotBeNull();
        returnedManufacturer.ManufacturerId.Should().Be(0);
        returnedManufacturer.Name.Should().BeNullOrEmpty();
        returnedManufacturer.Widgets.Should().BeNull();
    }

    [Fact]
    public async Task SetManufacturerInactive_SetsWidgetsForManufacturerInactive()
    {
        // Arrange: seed manufacturer and widget using a fresh context
        await using (var seedContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            seedContext.Manufacturers.Add(_testManufacturers[0]);
            await seedContext.SaveChangesAsync(TestContext.Current.CancellationToken);

            var widget1 = new WidgetModel
            {
                Name = "Widget1",
                ManufacturerId = _testManufacturers[0].ManufacturerId,
                ColourId = 1,
                StatusId = (int)PublicEnums.WidgetStatusEnum.Active
            };

            seedContext.Widgets.Add(widget1);
            await seedContext.SaveChangesAsync(TestContext.Current.CancellationToken);
        }

        // Act: update manufacturer (handler uses its own fresh context)
        _testManufacturers[0].StatusId = (int)PublicEnums.ManufacturerStatusEnum.Inactive;
        await _manufacturerCommandHandler.UpdateManufacturerAsync(_testManufacturers[0]);

        // Assert: read using a NEW fresh context
        await using var assertContext = await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);
        var updatedWidget = assertContext.Widgets
            .Single(w => w.ManufacturerId == _testManufacturers[0].ManufacturerId);

        updatedWidget.StatusId.Should().Be((int)PublicEnums.WidgetStatusEnum.Inactive);
    }

    [Fact]
    public async Task UpdateManufacturer_UpdatesManufacturer()
    {
        // Arrange
        var manufacturer = _testManufacturers[2];
        var newManufacturerName = "AceWidgets";
        var newManufacturerDescription = "New description";
        var newManufacturerMarketingInformation = "New marketing information";

        await using (var seedContext =
            await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            seedContext.Manufacturers.Add(manufacturer);

            await seedContext.SaveChangesAsync(
                TestContext.Current.CancellationToken);
        }

        // Act
        manufacturer.Name = newManufacturerName;
        manufacturer.Description = newManufacturerDescription;
        manufacturer.MarketingInformation = newManufacturerMarketingInformation;

        await _manufacturerCommandHandler.UpdateManufacturerAsync(manufacturer);

        // Assert
        await using var assertContext =
            await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);

        var updatedManufacturer = await assertContext.Manufacturers
            .AsNoTracking()
            .SingleAsync(
                m => m.ManufacturerId == manufacturer.ManufacturerId,
                TestContext.Current.CancellationToken);

        updatedManufacturer.Name.Should().Be(newManufacturerName);
        updatedManufacturer.Description.Should().Be(newManufacturerDescription);
        updatedManufacturer.MarketingInformation.Should().Be(newManufacturerMarketingInformation);
    }

    [Fact]
    public async Task UpdateManufacturer_UpdatesLastUpdated()
    {
        // Arrange
        var manufacturer = _testManufacturers[0];

        var originalDate = DateTime.Now.AddDays(-1);

        manufacturer.LastUpdated = originalDate;

        await using (var seedContext =
            await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken))
        {
            seedContext.Manufacturers.Add(manufacturer);

            await seedContext.SaveChangesAsync(
                TestContext.Current.CancellationToken);
        }

        // Act
        manufacturer.Name = "Updated Manufacturer";

        await _manufacturerCommandHandler.UpdateManufacturerAsync(manufacturer);

        // Assert using a fresh context
        await using var assertContext =
            await _factory.CreateDbContextAsync(TestContext.Current.CancellationToken);

        var updatedManufacturer = await assertContext.Manufacturers
            .AsNoTracking()
            .SingleAsync(m => m.ManufacturerId == manufacturer.ManufacturerId, TestContext.Current.CancellationToken);

        updatedManufacturer.LastUpdated.Should().NotBeNull();

        updatedManufacturer.LastUpdated.Should().BeAfter(originalDate);
    }

}
