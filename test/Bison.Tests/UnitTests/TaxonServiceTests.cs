namespace Bison.Tests.UnitTests;

using DTOs;
using Mocks;
using Moq;
using Services;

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


    // GetTaxonByVernacularName // THis is not implemented? How does this work?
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
        Assert.Equal(2, result.Count);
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
        Assert.Single(result);
        Assert.Equal(KnownName, result.First().VernacularName);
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
        Assert.Single(result);
        Assert.Equal(KnownName, result.First().VernacularName);
    }

    [Fact]
    public async Task GetTaxonOptions_MapsIdAndNameCorrectly()
    {
        // Arrange
        var service = getService();

        // Act
        var result = await service.GetTaxonOptions();

        // Assert
        var option = Assert.Single(result);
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
    
}