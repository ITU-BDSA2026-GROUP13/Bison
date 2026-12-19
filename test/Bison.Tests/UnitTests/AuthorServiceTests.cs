namespace Bison.Tests.UnitTests;

using Bison.Services;
using Bison.Tests.Mocks;

public class AuthorServiceTests
{
    
    [Fact]
    public async Task getAuthorById()
    {
        //Arrange
        var service = createService();
        var authorId = "1";
        
        //Act
        var result = await service.GetAuthorById(authorId);
        
        //Assert
        Assert.NotNull(result);
        Assert.Equal(authorId, result.Id);

    }

    // Helper to create service
    private static AuthorService createService()
    {
        var unitOfWork = MockIUnitOfWork.GetMock();
        var authorService = new AuthorService(unitOfWork.Object);
        return new AuthorService(unitOfWork.Object);
    }

}