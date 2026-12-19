namespace Bison.Tests.UnitTests;

using Bison.Core.DTOs;
using Bison.Core.Entities;
using Bison.Core.IRepositories;
using Bison.Infrastructure.Services;
using Bison.Tests.Mocks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Moq;

public class UserDataServiceTests
{
    [Fact]
    public async Task GetUserByIdAsync_KnownIdReturnsFullDTOFromKnownID()
    {
        // Arrange
        var service = CreateService();
        string id = "1";
        // Act
        UserDataDTO? result = await service.GetUserByIdAsync(id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("1", result.Id);
        Assert.Equal("User1", result.Username);
        Assert.Equal("USER1", result.NormalizedUsername);
        Assert.Equal("User1@fakemail.com", result.Email);
        Assert.Equal("USER1@FAKEMAIL.COM", result.NormalizedEmail);
        Assert.True(result.EmailConfirmed);
        Assert.Equal("1", result.PasswordHash);
        Assert.Equal("security-stamp-1", result.SecurityStamp);
        Assert.Equal("concurrency-stamp-1", result.ConcurrencyStamp);
        Assert.Equal("12345678", result.PhoneNumber);
        Assert.True(result.PhoneNumberConfirmed);
        Assert.True(result.TwoFactorEnabled);
        Assert.True(result.LockoutEnabled);
        Assert.Equal(2, result.AccessFailedCount);
    }

    [Fact]
    public async Task GetUserByIdASync_UnknownIdReturnsNull()
    {
        // Arrange
        var service = CreateService();
        string id = "-42";

        // Act
        var result = await service.GetUserByIdAsync(id);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetUserByIdAsync_PassesRequestedIdToRepository()
    {
        var repo = MockIUserDataRepository.GetMock();
        var service = CreateService(repo.Object);

        await service.GetUserByIdAsync("1");

        repo.Verify(r => r.GetByIdAsync("1"), Times.Once);
    }
    
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeleteUserData_UnknownUserThrowsKeyNotFoundException(bool deleteAll)
    {
        // Arrange
        var service = CreateService();
        string id = "-42";

        // Act
        // Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => service.DeleteUserData(id, deleteAll));
    }

    [Fact]
    public async Task DeleteUserData_AnonymizesAuthoredContentWithoutDeletingIt()
    {
        // Arrange
        var author = new Author
        {
            Id = "1",
            UserName = "User1",
            Email = "User1@fakeemail.com"
        };

        var repo = MockIUserDataRepository.GetMock();
        repo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(author);
        repo.Setup(r => r.DeleteUserByAuthorIdAsync(author)).ReturnsAsync(IdentityResult.Success);

        var unitOfWork = MockIUnitOfWork.GetMock();

        var commentRepo = unitOfWork.Object.commentRepo;
        var proposalRepo = unitOfWork.Object.proposalRepo;
        var observationRepo = unitOfWork.Object.observationRepo;

        var environment = Mock.Of<IWebHostEnvironment>();
        var logger = Mock.Of<ILogger<UserdataService>>();
        var service = new UserdataService(repo.Object, unitOfWork.Object, environment, logger);
        
        // Act
        await service.DeleteUserData("1", false);
        
        // Assert
        // Asserts that the anonymize methods were called
        Mock.Get(commentRepo).Verify(
            r => r.AnonymizeAuthoredAsync("1"), 
            Times.Once);
        Mock.Get(proposalRepo).Verify(
            r => r.AnonymizeAuthoredAsync("1"),
            Times.Once);
        Mock.Get(observationRepo).Verify(
            r => r.AnonymizeAuthoredAsync("1"),
            Times.Once);

        // Asserts that the delete methods were not called
        Mock.Get(commentRepo).Verify(
            r => r.DeleteAuthoredAsync(It.IsAny<string>()),
            Times.Never);
        Mock.Get(proposalRepo).Verify(
            r => r.DeleteAuthoredAsync(It.IsAny<string>()),
            Times.Never);
        Mock.Get(observationRepo).Verify(
            r => r.DeleteAuthoredAsync(It.IsAny<string>()),
            Times.Never);
        Mock.Get(observationRepo).Verify(
            r => r.GetAllObservationsByAuthor(It.IsAny<string>()),
            Times.Never);

        repo.Verify(
            r => r.DeleteUserByAuthorIdAsync(author),
            Times.Once);
    }
    
    [Fact]
    public async Task DeleteUserData_FullDeletionDeletesContentAndImages()
    {
        // Arrange
        var author = new Author
        {
            Id = "1",
            UserName = "User1",
            Email = "User1@fakemail.com"
        };

        var observations = new List<Observation>
        {
            new Observation { ImageFile = "bird.jpg" },
            new Observation { ImageFile = "missing.jpg" },
            new Observation { ImageFile = null }
        };

        var repo = MockIUserDataRepository.GetMock();
        repo.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(author);
        repo.Setup(r => r.DeleteUserByAuthorIdAsync(author))
            .ReturnsAsync(IdentityResult.Success);

        var unitOfWork = MockIUnitOfWork.GetMock();

        var commentRepo = unitOfWork.Object.commentRepo;
        var proposalRepo = unitOfWork.Object.proposalRepo;
        var observationRepo = unitOfWork.Object.observationRepo;

        Mock.Get(observationRepo)
            .Setup(r => r.GetAllObservationsByAuthor("1"))
            .ReturnsAsync(observations);

        var webRoot = Path.Combine(
            Path.GetTempPath(),
            $"BisonUserDataTest-{Guid.NewGuid()}");

        var imagesDirectory = Path.Combine(webRoot, "images");
        Directory.CreateDirectory(imagesDirectory);

        var imagePath = Path.Combine(imagesDirectory, "bird.jpg");
        await File.WriteAllTextAsync(imagePath, "test");

        var environment = Mock.Of<IWebHostEnvironment>(
            e => e.WebRootPath == webRoot);

        var logger = Mock.Of<ILogger<UserdataService>>();
        var service = new UserdataService(
            repo.Object,
            unitOfWork.Object,
            environment,
            logger);

        try
        {
            // Act
            await service.DeleteUserData("1", deleteAll: true);

            // Assert
            Assert.False(File.Exists(imagePath));

            // Asserts that the deletion methods were called once.
            Mock.Get(observationRepo).Verify(
                r => r.GetAllObservationsByAuthor("1"),
                Times.Once);
            Mock.Get(commentRepo).Verify(
                r => r.DeleteAuthoredAsync("1"),
                Times.Once);
            Mock.Get(proposalRepo).Verify(
                r => r.DeleteAuthoredAsync("1"),
                Times.Once);
            Mock.Get(observationRepo).Verify(
                r => r.DeleteAuthoredAsync("1"),
                Times.Once);

            // Asserts that the anonymize methods were not called.
            Mock.Get(commentRepo).Verify(
                r => r.AnonymizeAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            Mock.Get(proposalRepo).Verify(
                r => r.AnonymizeAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            Mock.Get(observationRepo).Verify(
                r => r.AnonymizeAuthoredAsync(It.IsAny<string>()),
                Times.Never);

            repo.Verify(
                r => r.DeleteUserByAuthorIdAsync(author),
                Times.Once);
        }
        finally
        {
            if (Directory.Exists(webRoot))
                Directory.Delete(webRoot, recursive: true);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task DeleteUserData_IdentityDeletionFailureThrowsInvalidOperationException(
        bool deleteAll)
    {
        // Arrange
        var author = new Author
        {
            Id = "1",
            UserName = "User1",
            Email = "User1@fakemail.com"
        };

        var repo = MockIUserDataRepository.GetMock();
        repo.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(author);
        repo.Setup(r => r.DeleteUserByAuthorIdAsync(author))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError
                {
                    Description = "Deletion failed"
                }));

        var unitOfWork = MockIUnitOfWork.GetMock();

        var environment = Mock.Of<IWebHostEnvironment>();
        var logger = Mock.Of<ILogger<UserdataService>>();
        var service = new UserdataService(
            repo.Object,
            unitOfWork.Object,
            environment,
            logger);

        // Act
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteUserData("1", deleteAll));

        // Assert
        Assert.Contains("Deletion failed", exception.Message);
        var commentRepo = Mock.Get(unitOfWork.Object.commentRepo);
        var proposalRepo = Mock.Get(unitOfWork.Object.proposalRepo);
        var observationRepo = Mock.Get(unitOfWork.Object.observationRepo);

        if (deleteAll)
        {
            observationRepo.Verify(r => r.GetAllObservationsByAuthor("1"), Times.Once);
            commentRepo.Verify(r => r.DeleteAuthoredAsync("1"), Times.Once);
            proposalRepo.Verify(r => r.DeleteAuthoredAsync("1"), Times.Once);
            observationRepo.Verify(r => r.DeleteAuthoredAsync("1"), Times.Once);
            commentRepo.Verify(
                r => r.AnonymizeAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            proposalRepo.Verify(
                r => r.AnonymizeAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            observationRepo.Verify(
                r => r.AnonymizeAuthoredAsync(It.IsAny<string>()),
                Times.Never);
        }
        else
        {
            commentRepo.Verify(r => r.AnonymizeAuthoredAsync("1"), Times.Once);
            proposalRepo.Verify(r => r.AnonymizeAuthoredAsync("1"), Times.Once);
            observationRepo.Verify(r => r.AnonymizeAuthoredAsync("1"), Times.Once);
            commentRepo.Verify(
                r => r.DeleteAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            proposalRepo.Verify(
                r => r.DeleteAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            observationRepo.Verify(
                r => r.DeleteAuthoredAsync(It.IsAny<string>()),
                Times.Never);
            observationRepo.Verify(
                r => r.GetAllObservationsByAuthor(It.IsAny<string>()),
                Times.Never);
        }

        repo.Verify(
            r => r.DeleteUserByAuthorIdAsync(author),
            Times.Once);
    }

    [Fact]
    public async Task DeleteUserData_FailedIdentityDeletionKeepsImage()
    {
        var author = new Author { Id = "1", UserName = "User1" };
        var imageFileName = "bird.jpg";
        var repo = new Mock<IUserDataRepository>();
        repo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(author);
        repo.Setup(r => r.DeleteUserByAuthorIdAsync(author))
            .ReturnsAsync(IdentityResult.Failed(
                new IdentityError { Description = "Deletion failed" }));

        var observationRepo = new Mock<IObservationRepository>();
        observationRepo.Setup(r => r.GetAllObservationsByAuthor("1"))
            .ReturnsAsync(new List<Observation>
            {
                new Observation { ImageFile = imageFileName }
            });
        var unitOfWork = CreateUnitOfWork(
            new Mock<ICommentRepository>(),
            new Mock<IProposalRepository>(),
            observationRepo);

        var webRoot = CreateWebRootWithImage(imageFileName, out var imagePath);
        var environment = Mock.Of<IWebHostEnvironment>(e => e.WebRootPath == webRoot);
        var service = new UserdataService(
            repo.Object,
            unitOfWork.Object,
            environment,
            Mock.Of<ILogger<UserdataService>>());

        try
        {
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.DeleteUserData("1", deleteAll: true));

            Assert.True(File.Exists(imagePath));
            repo.Verify(r => r.DeleteUserByAuthorIdAsync(author), Times.Once);
        }
        finally
        {
            DeleteWebRoot(webRoot);
        }
    }

    [Fact]
    public async Task DeleteUserData_LogsIOExceptionWhenImageCannotBeDeleted()
    {
        await AssertImageDeletionFailureIsLogged(
            "not-a-directory/bird.jpg",
            imagePath => File.WriteAllText(
                Path.GetDirectoryName(imagePath)!,
                "blocks the image directory"),
            typeof(IOException));
    }

    [Fact]
    public async Task DeleteUserData_LogsUnauthorizedAccessWhenImagePathIsDirectory()
    {
        await AssertImageDeletionFailureIsLogged(
            "image-directory",
            imagePath => Directory.CreateDirectory(imagePath),
            typeof(UnauthorizedAccessException));
    }

    private static async Task AssertImageDeletionFailureIsLogged(
        string imageFileName,
        Action<string> createBlockingPath,
        Type expectedExceptionType)
    {
        var author = new Author { Id = "1", UserName = "User1" };
        var repo = new Mock<IUserDataRepository>();
        repo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(author);
        repo.Setup(r => r.DeleteUserByAuthorIdAsync(author))
            .ReturnsAsync(IdentityResult.Success);

        var observationRepo = new Mock<IObservationRepository>();
        observationRepo.Setup(r => r.GetAllObservationsByAuthor("1"))
            .ReturnsAsync(new List<Observation>
            {
                new Observation { ImageFile = imageFileName }
            });
        var unitOfWork = CreateUnitOfWork(
            new Mock<ICommentRepository>(),
            new Mock<IProposalRepository>(),
            observationRepo);

        var webRoot = Path.Combine(
            Path.GetTempPath(),
            $"BisonUserDataTest-{Guid.NewGuid()}");
        var imagesDirectory = Path.Combine(webRoot, "images");
        Directory.CreateDirectory(imagesDirectory);
        var imagePath = Path.Combine(imagesDirectory, imageFileName);
        createBlockingPath(imagePath);

        var environment = Mock.Of<IWebHostEnvironment>(e => e.WebRootPath == webRoot);
        var logger = new Mock<ILogger<UserdataService>>();
        var service = new UserdataService(
            repo.Object,
            unitOfWork.Object,
            environment,
            logger.Object);

        try
        {
            await service.DeleteUserData("1", deleteAll: true);

            VerifyImageDeletionErrorLogged(logger, expectedExceptionType);
            repo.Verify(r => r.DeleteUserByAuthorIdAsync(author), Times.Once);
        }
        finally
        {
            DeleteWebRoot(webRoot);
        }
    }

    private static void VerifyImageDeletionErrorLogged(
        Mock<ILogger<UserdataService>> logger,
        Type expectedExceptionType)
    {
        logger.Verify(
            l => l.Log(
                LogLevel.Error,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((state, _) =>
                    (Convert.ToString(state) ?? string.Empty).Contains("Account was deleted")),
                It.Is<Exception>(exception =>
                    expectedExceptionType.IsInstanceOfType(exception)),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.Once);
    }

    private static Mock<IUnitOfWork> CreateUnitOfWork(
        Mock<ICommentRepository> commentRepo,
        Mock<IProposalRepository> proposalRepo,
        Mock<IObservationRepository> observationRepo)
    {
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(u => u.commentRepo).Returns(commentRepo.Object);
        unitOfWork.Setup(u => u.proposalRepo).Returns(proposalRepo.Object);
        unitOfWork.Setup(u => u.observationRepo).Returns(observationRepo.Object);
        return unitOfWork;
    }

    private static string CreateWebRootWithImage(
        string imageFileName,
        out string imagePath)
    {
        var webRoot = Path.Combine(
            Path.GetTempPath(),
            $"BisonUserDataTest-{Guid.NewGuid()}");
        var imagesDirectory = Path.Combine(webRoot, "images");
        Directory.CreateDirectory(imagesDirectory);
        imagePath = Path.Combine(imagesDirectory, imageFileName);
        File.WriteAllText(imagePath, "test");
        return webRoot;
    }

    private static void DeleteWebRoot(string webRoot)
    {
        if (Directory.Exists(webRoot))
            Directory.Delete(webRoot, recursive: true);
    }
    
    
    
    
    
    // Helper for each test
    private static UserdataService CreateService(
        IUserDataRepository? repository = null)
    {
        var unitOfWork = MockIUnitOfWork.GetMock();
        var environment = Mock.Of<IWebHostEnvironment>();
        var logger = Mock.Of<ILogger<UserdataService>>();

        return new UserdataService(
            repository ?? MockIUserDataRepository.GetMock().Object,
            unitOfWork.Object,
            environment,
            logger);
    }
}