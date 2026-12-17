namespace Bison.Tests.UnitTests;

using Bison.Core.Services;
using Bison.Infrastructure.Services;
using Bison.Tests.Mocks;

public class ObservationServiceTests
{
    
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
        var result = await service.GetObservationByTaxonAndAuthorAndPage("MSTSNM:Arter:c68811f4-f785-ea11-aa77-501ac539d1e", "69");
        
        // Assert
        Assert.Single(result);
        Assert.Equal(67, result[0].ObservationId);
    }

    [Fact]
    public async Task GetObservationByTaxonAndAuthorAndPage_TaxonWithoutDanishName_UsesDwcTaxonId()
    {
        // Arrange
        var service = CreateService();
        string taxonId = "Anders"; // taxon2's dwc_TaxonID
        string authorId = "69"; // author2, who owns observation 67

        // Act
        var result = await service.GetObservationByTaxonAndAuthorAndPage(taxonId, authorId);

        // Assert
        var dto = Assert.Single(result);
        Assert.Equal(67, dto.ObservationId);
        Assert.Equal("Anders", dto.TaxonName);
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
        Assert.Equal(3, result.Count);
    }
    
    [Fact]
    public async Task GetObservationByTaxonAndPage_KeepsRepositoryOrder()
    {
        // Arrange
        var service = CreateService();
        
        // Act
        var result = await service.GetObservationByTaxonAndPage(null, 1);

        // Assert
        Assert.Equal(new long[] {8, 67, 9}, result.Select(o => o.ObservationId));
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

    [Fact]
    private async Task GetObservationByAuthor()
    {
        // Arrange
        var service = CreateService();
        string authorId = "1";

        // Act
        List<DTOs.ObservationDTO> result = await service.GetObservationByAuthor(authorId);

        // Assert
        Assert.Equal("Mikkel", result[0].AuthorName);
        Assert.True(result.Count == 2);
        Assert.Equal("Mikkel", result[1].AuthorName);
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