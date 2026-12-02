namespace Bison.Tests.UnitTests;

using DTOs;
using Mocks;
using Services;

public class UserDataServiceTests
{
    [Fact]
    public async Task GetByIdAsync()
    {
        // Arrange
        var userData = MockIUserDataRepository.GetMock();
        var service = new UserdataService(userData.Object);
        string id = "1";
        // Act
        UserDataDTO? result = await service.GetUserByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        
        Assert.Equal("User1", result.Username);
        Assert.NotEqual("User2@fakemail.com", result.Email);
    }
}