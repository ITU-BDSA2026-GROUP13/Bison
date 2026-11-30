namespace Bison.Tests.UnitTests;

using Bison.Services;
using Bison.Tests.Mocks;
using Bison.Razor.Pages;


public class ObservationServiceTests
{
    const long Limit = 15 * 1024 * 1024;

    // Tests GetObservationById()
    [Fact]
    public async Task canReturnObservationWithValidID()
    {
        // Arrange
        var service = CreateService();
        long id = 67;
        
        // Act
        var result = await service.GetObservationById(id);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal(id, result.ObservationId);
        Assert.Equal("69", result.AuthorId);
    }

    [Fact]
    public async Task returnsNullOnNonExistingID()
    {
        // Arrange
        var service = CreateService();
        long id = 68;
        
        // Act
        var result = await service.GetObservationById(id);
        
        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetObservationById_TaxonWithoutDanishNameUsesDwcTaxonId()
    {
        // Arrange
        var service = CreateService();
        long id = 67;
        
        // Act
        var result = await service.GetObservationById(id);
        
        // Assert
        Assert.NotNull(result);
        Assert.Equal("Anders", result.TaxonName);
    }
    
    // Tests GetObservationByTaxonAndAuthorAndPage()

    [Fact]
    public async Task GetObservationByTaxonAndAuthorAndPage_ReturnsOnlyThatAuthorsObservations()
    {
        // Arrange
        var service = CreateService();
        
        // Act
        var result = await service.GetObservationByTaxonAndAuthorAndPage(null, "69", 1);
        
        // Assert
        Assert.Single(result);
        Assert.Equal(67, result[0].ObservationId);
    }

    [Fact]
    public async Task GetObservationByTaxonAndAuthorAndPage_TaxonWithoutDanishName_UsesDwcTaxonId()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = await service.GetObservationByTaxonAndAuthorAndPage(null, "69", 1);

        // Assert
        Assert.Equal("Anders", result[0].TaxonName);
    }
    
    
    // Tests GetObservationByTaxonAndPage
    [Fact]
    public async Task GetObservationByTaxonAndPage_ReturnsOneDtoPerObservation()
    {
        // Arrange
        var service = CreateService();
        
        // Act
        var result = await service.GetObservationByTaxonAndPage(null, 1);
        
        // Assert
        Assert.Equal(2, result.Count);
    }
    
    [Fact]
    public async Task GetObservationByTaxonAndPage_KeepsRepositoryOrder()
    {
        // Arrange
        var service = CreateService();
        
        // Act
        var result = await service.GetObservationByTaxonAndPage(null, 1);

        // Assert
        Assert.Equal(new long[] {8, 67}, result.Select(o => o.ObservationId));
    }

    [Fact]
    public async Task GetObservationByTaxonAndPage_MapsAllFields()
    {
        // Arrange
        var service = CreateService();
        
        // Act
        var result = await service.GetObservationByTaxonAndPage(null, 1);

        // Assert
        var dto = result[0];
        Assert.Equal(8, dto.ObservationId);
        Assert.Equal("1", dto.AuthorId);
        Assert.Equal("Mikkel", dto.AuthorName);
        Assert.Equal("Der en fugl", dto.Text);
        Assert.Equal("MSTSNM:Arter:c68811f4-f785-ea11-aa77-501ac539d1ea", dto.dwc_TaxonId);
        Assert.Equal("Tophejre", dto.TaxonName);
        Assert.Equal("2026-10-16 12:00:00", dto.TimeStamp);
    }
    

    [Theory]
    [InlineData("heron.jpg", 1000, true)]
    [InlineData("heron.jpeg", 1000, true)]
    [InlineData("HERON.PNG", 1000, true)]            // upper case
    [InlineData("heron.gif", 1000, false)]
    [InlineData("heron.jpg.exe", 1000, false)]       // double extension
    [InlineData("heron", 1000, false)]               // no extension
    [InlineData("heron.jpg", Limit, true)]           // exactly at the limit
    [InlineData("heron.jpg", Limit + 1, false)]      // one byte over
    public void IsValidImage_FollowsTheRules(string fileName, long length, bool expected)
    {
        // Act
        var result = ObservationFormPageModel.IsValidImage(fileName, length);

        // Assert
        Assert.Equal(expected, result);
    }
    
    // Helper to create service
    private static ObservationService CreateService()
    {
        var unitOfWork = MockIUnitOfWork.GetMock();
        var authorService = new AuthorService(unitOfWork.Object);
        var taxonService = new TaxonService(unitOfWork.Object);
        return new ObservationService(unitOfWork.Object, new ObservationFilterService(), authorService, taxonService);
    }
    
}