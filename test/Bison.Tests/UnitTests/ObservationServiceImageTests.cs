namespace Bison.Tests.IntegrationTests;

using Microsoft.AspNetCore.Http;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.EFCore;
using Bison.Core.Services;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.Services;
using Bison.Core.DTOs.Form;

public class ObservationServiceImageTests : IDisposable
{
    // Setup for the In-memory SQLite DB (same as ObservationRepositoryTests)
    readonly SqliteConnection _connection;
    readonly DbContextOptions<BisonDBContext> _contextOptions;
    readonly TestData _data;

    public ObservationServiceImageTests()
    {
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();

        _contextOptions = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(_connection)
            .Options;

        using var context = new BisonDBContext(_contextOptions);
        context.Database.EnsureCreated();
        _data = TestDbInitializer.Seed(context);
    }

    BisonDBContext CreateContext() => new BisonDBContext(_contextOptions);

    ObservationService CreateService(BisonDBContext context)
    {
        var unitOfWork = new UnitOfWork(context);
        return new ObservationService(
            unitOfWork,
            new ObservationFilterService(),
            new AuthorService(unitOfWork),
            new TaxonService(unitOfWork));
    }

    public void Dispose() => _connection.Dispose();

    // Tests for CreateObservation

    [Fact]
    public async Task CreateObservation_UsesCorrectAuthorAndTaxon()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);
        var dto = new ObservationCreateDTO
        {
            TaxonId = _data.Heron.dwc_TaxonID,
            ObservationText = "A heron by the river"
        };

        // Act
        await service.CreateObservation(dto, _data.AuthorB.Id);

        // Assert (fresh context, so nothing comes from the change tracker)
        using var assertContext = CreateContext();
        var saved = assertContext.Observations
            .Include(o => o.Author)
            .Include(o => o.Taxon)
            .Single(o => o.Text == "A heron by the river");
        Assert.Equal(_data.AuthorB.Id, saved.Author.Id);
        Assert.Equal(_data.Heron.dwc_TaxonID, saved.Taxon.dwc_TaxonID);
    }

    [Fact]
    public async Task CreateObservation_StoresFileName_NotTheImage()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);
        var file = new FormFile(new MemoryStream(new byte[] { 1, 2, 3 }), 0, 3, "Image", "heron.jpg");
        var dto = new ObservationCreateDTO
        {
            TaxonId = _data.Heron.dwc_TaxonID,
            ObservationText = "A heron with a picture",
            Image = file,                  // the service must ignore the file itself
            ImageFile = "abc123.jpg"       // only this string is stored
        };

        // Act
        await service.CreateObservation(dto, _data.AuthorB.Id);

        // Assert
        using var assertContext = CreateContext();
        var saved = assertContext.Observations.Single(o => o.Text == "A heron with a picture");
        Assert.Equal("abc123.jpg", saved.ImageFile);
    }

    [Fact]
    public async Task CreateObservation_WithoutImage_ImageFileIsNull()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);
        var dto = new ObservationCreateDTO
        {
            TaxonId = _data.Heron.dwc_TaxonID,
            ObservationText = "A heron without a picture"
        };

        // Act
        await service.CreateObservation(dto, _data.AuthorB.Id);

        // Assert
        using var assertContext = CreateContext();
        var saved = assertContext.Observations.Single(o => o.Text == "A heron without a picture");
        Assert.Null(saved.ImageFile);
    }

    [Fact]
    public async Task CreateObservation_UnknownTaxon_ThrowsAndSavesNothing()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);
        var expectedCount = context.Observations.Count();
        var dto = new ObservationCreateDTO { TaxonId = "missing", ObservationText = "Unknown" };

        // Act + Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateObservation(dto, _data.AuthorB.Id));

        using var assertContext = CreateContext();
        Assert.Equal(expectedCount, assertContext.Observations.Count());
    }

    [Fact]
    public async Task CreateObservation_UnknownAuthor_ThrowsAndSavesNothing()
    {
        // Arrange
        using var context = CreateContext();
        var service = CreateService(context);
        var expectedCount = context.Observations.Count();
        var dto = new ObservationCreateDTO
        {
            TaxonId = _data.Heron.dwc_TaxonID,
            ObservationText = "Unknown author"
        };

        // Act + Assert
        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateObservation(dto, "no-such-author"));

        using var assertContext = CreateContext();
        Assert.Equal(expectedCount, assertContext.Observations.Count());
    }

    // Tests for GetObservationById (the ImageFile has to reach the DTO)

    [Fact]
    public async Task GetObservationById_ReturnsImageFileInDto()
    {
        // Arrange: catches the bug where Translater forgets to copy ImageFile
        using var context = CreateContext();
        var service = CreateService(context);
        await service.CreateObservation(new ObservationCreateDTO
        {
            TaxonId = _data.Heron.dwc_TaxonID,
            ObservationText = "Heron with image",
            ImageFile = "abc123.jpg"
        }, _data.AuthorB.Id);
        var id = context.Observations.Single(o => o.Text == "Heron with image").PostId;

        // Act
        var result = await service.GetObservationById(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("abc123.jpg", result.ImageFileString);
    }

    [Fact]
    public async Task GetObservationById_ObservationFromBeforeTheFeature_HasNoImage()
    {
        // Arrange: seeded observations are like the old ones, they never had a picture
        using var context = CreateContext();
        var service = CreateService(context);
        long id = _data.ObservationWithComments.PostId;

        // Act
        var result = await service.GetObservationById(id);

        // Assert
        Assert.NotNull(result);
        Assert.Null(result.ImageFileString);
    }
}