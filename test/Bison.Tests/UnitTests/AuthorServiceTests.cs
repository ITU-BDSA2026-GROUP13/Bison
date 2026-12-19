namespace Bison.Tests.UnitTests;

using Bison.Tests.Mocks;
using Bison.Core.Services;

public class AuthorServiceTests
{
    [Fact]
    public async Task Get_Author_By_Id()
    {
        // Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new AuthorService(unitOfWork.Object);
        string aId = "1";
        string aId2 = "3";

        // Act
        var result = await service.GetAuthorById(aId);
        var result2 = await service.GetAuthorById(aId2);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result2);
        Assert.Equal(result.UserName, "User1");
        Assert.NotEqual(result.Email, result2.Email);
        Assert.Equal(result.Email, "User1@fakemail.com");
        Assert.Equal(result.PasswordHash,"1");

    }   

    [Fact]
    public async Task Check_Get_Author_By_ID_With_Wrong_ID()
    {
        // Arrange
        var unitOfWork = MockIUnitOfWork.GetMock();
        var service = new AuthorService(unitOfWork.Object);

        string aId = "69";

        // Act
        var result = await service.GetAuthorById(aId);

        // Assert
        Assert.Null(result);
    }

    private static AuthorService createService()
    {
        var unitOfWork = MockIUnitOfWork.GetMock();
        var authorService = new AuthorService(unitOfWork.Object);
        return new AuthorService(unitOfWork.Object);
    }
}