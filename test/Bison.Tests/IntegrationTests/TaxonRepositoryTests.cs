namespace Bison.Tests.IntegrationTests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Infrastructure.Repositories;
using Bison.Infrastructure.EFCore;
using Bison.Core.Entities;

public class TaxonRepositoryTests
{
    // Setup for the In-memory SQLite DB
    readonly SqliteConnection _connection;
    readonly DbContextOptions<BisonDBContext> _contextOptions;
    readonly TestData _data;
    
    public TaxonRepositoryTests()
    {
        // Open connection to sqlite in-memory DB
        _connection = new SqliteConnection("Filename=:memory:");
        _connection.Open();
        
        // Apply options to be used for this test suite
        _contextOptions = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(_connection)
            .Options;
        
        // Create schema and seed DB
        using var context = new BisonDBContext(_contextOptions);
        context.Database.EnsureCreated();
        _data = TestDbInitializer.Seed(context);
    }

    BisonDBContext CreateContext() => new BisonDBContext(_contextOptions);

    public void Dispose() => _connection.Dispose();
    
    
    //Tests for GetTaxonById
    [Fact]
    public async Task GetTaxonById_ReturnedCorrectId()
    {
        // Arrange
        string expected_dwc_TaxonID = "TEST:heron";
        using var context = CreateContext();
        var repo = new TaxonRepository(context);

        // Act
        var result = await repo.GetTaxonById(expected_dwc_TaxonID);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expected_dwc_TaxonID, result.dwc_TaxonID);
    }

    [Fact]
    public async Task GetTaxonById_UsingNonExistingTaxon()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);

        // Act
        var result = await repo.GetTaxonById("lars");

        // Assert
        Assert.Null(result);
    }
    
    // GetTaxonByVernacularName is not implemented. No tests for for now.

    // GetAllTaxons
    [Fact]
    public async Task GetAllTaxons_ReturnsAllTaxons()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);
        int expectedCount = context.Taxons.Count();

        // Act
        var result = await repo.GetAllTaxons();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public async Task GetAllTaxons_OrderedById()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);

        // Act
        var result = await repo.GetAllTaxons();

        // Assert
        Assert.NotNull(result);
        Assert.True(result[0].TaxonId < result[1].TaxonId);
        Assert.True(result[1].TaxonId < result.Last().TaxonId);
    }

    // GetAllTaxonsWithVernacularName
    [Fact]
    public async Task GetAllTaxonsWithVernacularName_ReturnsOnlyTaxonsWithVernacularName()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);
        string taxonIdForUnnamedTaxon = "TEST:unnamed";

        // Act
        var result = await repo.GetAllTaxonsWithVernacularName();

        // Assert
        Assert.NotNull(result);
        Assert.All(result, t => Assert.NotNull(t.VernacularName));
        Assert.DoesNotContain(result, t => t.dwc_TaxonID == taxonIdForUnnamedTaxon);
    }

    [Fact]
    public async Task GetAllTaxonsWithVernacularName_OrderedByName()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);

        // Act
        var result = await repo.GetAllTaxonsWithVernacularName();

        // Assert
        Assert.NotNull(result);
        Assert.True(result.First().VernacularName.CompareTo(result.Last().VernacularName) < 0);
    }

    // GetTaxonOptions

    [Fact]
    public async Task GetTaxonOptions_ReturnsAllTaxonsWithVernacularName()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);
        int expectedCount = context.Taxons.Count(t => t.VernacularName != null);

        // Act
        var result = await repo.GetTaxonOptions();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedCount, result.Count);
    }

    [Fact]
    public async Task GetTaxonOptions_DTOsAssignedCorrectly()
    {
        // Arrange
        using var context = CreateContext();
        var repo = new TaxonRepository(context);
        var expectedTaxons = await repo.GetAllTaxonsWithVernacularName();
        Assert.NotEmpty(expectedTaxons); // Quick Checker

        // Act
        var result = await repo.GetTaxonOptions();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedTaxons[0].dwc_TaxonID, result[0].dwc_TaxonId);
        Assert.Equal(expectedTaxons[0].VernacularName, result[0].VernacularName);
    }

}