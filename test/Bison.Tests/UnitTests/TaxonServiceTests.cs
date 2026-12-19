namespace Bison.Tests.UnitTests;

using Bison.Core.Services;
using Bison.Core.DTOs;
using Mocks;

public class TaxonServiceTests
{
    private const string KnownId = "MSTSNM:Arter:c68811f4-f785-ea11-aa77-501ac539d1ea";
    private const string KnownName = "Tophejre";
    private const string IdWithoutName = "Anders";
    
    private TaxonService getService()
    {
        var unitOfWorkMock = MockIUnitOfWork.GetMock();
        return new TaxonService(unitOfWorkMock.Object);
    }
    
    // GetTaxonById
    [Fact]
    public async Task GetTaxonById_ReturnsTaxonWhenIdExists()
    {
        // Arrange
        var service = getService();
        
        // Act
        var result = await service.GetTaxonById(KnownId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(KnownName, result.VernacularName);
    }
    
    [Fact]
    public async Task GetTaxonById_ReturnsNullWhenIdDoesNotExist()
    {
        // Arrange
        var service = getService();
        
        // Act
        var result = await service.GetTaxonById("does-not-exist");

        Assert.Null(result);
    }


    // GetTaxonByVernacularName
    // NOTE: This method is not implemented in the real repo. We are testing the services ability to call a repo, not the actual repo. 
    [Fact]
    public async Task GetTaxonByVernacularName_ReturnsTaxonWhenNameExists()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonByVernacularName(KnownName);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(KnownId, result.dwc_TaxonID);
    }

    [Fact]
    public async Task GetTaxonByVernacularName_ReturnsNullWhenNameDoesNotExist()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonByVernacularName("does-not-exist");

        // Assert
        Assert.Null(result);
    }


    // GetAllTaxons
    [Fact]
    public async Task GetAllTaxons_ReturnsAllTaxaIncludingThoseWithoutName()
    {
        // Arrange
        var service = getService();
        
        // Act
        var result = await service.GetAllTaxons();

        // Assert
        Assert.Equal(4, result.Count);
        Assert.Contains(result, t => t.dwc_TaxonID == KnownId);
        Assert.Contains(result, t => t.dwc_TaxonID == IdWithoutName);
    }


    // GetAllTaxonsWithVernacularName
    [Fact]
    public async Task GetAllTaxonsWithVernacularName_ReturnsOnlyTaxaWithName()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetAllTaxonsWithVernacularName();

        // Assert
        Assert.Contains(KnownName, result.Select(t => t.VernacularName));
        Assert.DoesNotContain(result, t => t.dwc_TaxonID == IdWithoutName);
    }


    // GetTaxonOptions
    [Fact]
    public async Task GetTaxonOptions_ReturnsTaxaWithVernacularName()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonOptions();
        
        // Assert
        Assert.Equal(3, result.Count);
        Assert.Contains(KnownName, result.Select(r => r.VernacularName));
    }

    [Fact]
    public async Task GetTaxonOptions_MapsIdAndNameCorrectly()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonOptions();

        // Assert
        var option = result.FirstOrDefault(o => o.dwc_TaxonId == KnownId);
        Assert.NotNull(option);
        Assert.Equal(KnownId, option.dwc_TaxonId);
        Assert.Equal(KnownName, option.VernacularName);
    }
    
    [Fact]
    public async Task GetTaxonOptions_DoesNotIncludeTaxonWithoutVernacularName()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonOptions();

        // Assert
        Assert.DoesNotContain(result, o => o.dwc_TaxonId == IdWithoutName);
    }
    

    //GetTaxonStats
    [Fact]
    public async Task GetTaxonStats_ReturnsData()
    {
        // Arrange
        var service = getService();
        int expectedSightingsOnKnownTaxon = 7; // Based on the mock setup in MockIObservationRepository

        // Act
        var result = await service.GetTaxonStats();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedSightingsOnKnownTaxon, result.FirstOrDefault(s => s.dwc_TaxonID == KnownId)?.Count);
    }

    [Fact]
    public async Task GetTaxonStats_StatDTOsCreatedProperly()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonStats();

        // Assert
        var stat = result.First();
        Assert.IsType<TaxonStatDTO>(stat);
        Assert.NotNull(stat.dwc_TaxonID); // Contains Id
        Assert.NotNull(stat.VernacularName); // Contains Name
        Assert.NotNull(stat.Count); // Contains Count
    }

    [Fact]
    public async Task GetTaxonStats_OrderedByCount()
    {
        // Arrange
        var service = getService();
        string fakeTaxonId1 = "FakeTaxonId1";

        // Act
        var result = await service.GetTaxonStats();

        // Assert
        Assert.Equal(KnownId, result.First().dwc_TaxonID); // Highest count comes first
        Assert.Contains(result, s => s.dwc_TaxonID == fakeTaxonId1); // Still contains other taxa
    }

    [Fact]
    public async Task GetTaxonStats_OrderedByCountAndName()
    {
        // Arrange
        var service = getService();
        string fakeTaxonId1 = "FakeTaxonId1"; // Name: Alice, Count: 6
        string fakeTaxonId2 = "FakeTaxonId2"; // Name: Bob, Count: 6

        // Act
        var result = await service.GetTaxonStats();

        // Assert
        Assert.Equal(KnownId, result.First().dwc_TaxonID); // Highest count comes first
        Assert.Equal(fakeTaxonId1, result[1].dwc_TaxonID); // Alice comes before Bob alphabetically
        Assert.Equal(fakeTaxonId2, result[2].dwc_TaxonID); // Bob is last
    }
}