namespace Bison.Tests.IntegrationTests;

using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Moq;
using Bison.Core.Entities;
using Bison.Infrastructure.EFCore;
using Bison.Infrastructure.Repositories;

public class UserDataRepositoryTests : IDisposable
{
    readonly SqliteConnection _connection;
    readonly DbContextOptions<BisonDBContext> _contextOptions;
    readonly TestData _data;
    BisonDBContext CreateContext() => new BisonDBContext(_contextOptions);

    public void Dispose() => _connection.Dispose();

    public UserDataRepositoryTests()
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

    [Fact]
    public async Task GetByIdAsync()
    {
        //Arrange
        using var context = CreateContext();
        using var userManager = TestUserInitializer.Create(context);
        var userdataRepo = new UserDataRepository(userManager);
        var expected = _data.OtherObservation.Author
            ?? throw new InvalidOperationException("Seeded observation has no author");

        //Act
        var result = await userdataRepo.GetByIdAsync(expected.Id);

        //Assert
        var actual = result ?? throw new InvalidOperationException("Seeded author was not found");
        Assert.Equal(expected.Id, actual.Id);
        Assert.Equal(expected.UserName, actual.UserName);
    }

    [Fact]
    public async Task GetByIdAsync_UnknownId_ReturnsNull()
    {
        using var context = CreateContext();
        using var userManager = TestUserInitializer.Create(context);
        var userDataRepo = new UserDataRepository(userManager);

        var result = await userDataRepo.GetByIdAsync("does-not-exist");

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteUserByAuthorIdAsync_DeletesUser()
    {
        using var context = CreateContext();
        using var userManager = TestUserInitializer.Create(context);
        var userDataRepo = new UserDataRepository(userManager);
        var authorId = (_data.OtherObservation.Author
            ?? throw new InvalidOperationException("Seeded observation has no author")).Id;
        var author = await userManager.FindByIdAsync(authorId);

        var savedAuthor = author ?? throw new InvalidOperationException("Seeded author was not found");

        var result = await userDataRepo.DeleteUserByAuthorIdAsync(savedAuthor);

        Assert.True(result.Succeeded);
        Assert.Null(await userManager.FindByIdAsync(authorId));
    }

    [Fact]
    public async Task DeleteUserByAuthorIdAsync_ReturnsIdentityFailure()
    {
        var userManager = CreateUserManagerMock();
        var author = new Author { Id = "author-id", UserName = "Author" };
        var expected = IdentityResult.Failed(
            new IdentityError { Description = "Deletion failed" });
        userManager.Setup(m => m.DeleteAsync(author)).ReturnsAsync(expected);
        var userDataRepo = new UserDataRepository(userManager.Object);

        var result = await userDataRepo.DeleteUserByAuthorIdAsync(author);

        Assert.Same(expected, result);
        userManager.Verify(m => m.DeleteAsync(author), Times.Once);
    }

    private static Mock<UserManager<Author>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<Author>>();

        return new Mock<UserManager<Author>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            new PasswordHasher<Author>(),
            Array.Empty<IUserValidator<Author>>(),
            Array.Empty<IPasswordValidator<Author>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Mock.Of<IServiceProvider>(),
            NullLogger<UserManager<Author>>.Instance);
    }
}