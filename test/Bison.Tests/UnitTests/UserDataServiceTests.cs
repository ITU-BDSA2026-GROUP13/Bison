namespace Bison.Tests.UnitTests;

using DTOs;
using Mocks;
using Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Moq;

public class UserDataServiceTests
{
    [Fact]
    public async Task GetByIdAsync()
    {
        // Arrange
        var service = CreateService();
        string id = "1";
        // Act
        UserDataDTO? result = await service.GetUserByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        
        Assert.Equal("User1", result.Username);
        Assert.NotEqual("User2@fakemail.com", result.Email);
    }
    
    // Helper for each test
    private static UserdataService CreateService()
    {
        var repo = MockIUserDataRepository.GetMock();
        var unitOfWork = MockIUnitOfWork.GetMock();
        var environment = Mock.Of<IWebHostEnvironment>();
        var logger = Mock.Of<ILogger<UserdataService>>();

        return new UserdataService(repo.Object, unitOfWork.Object, environment, logger);
    }
}