namespace Bison.Tests.IntegrationTests;

using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Repository;

public class UserDataRepositoryTests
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
        var expected = _data.OtherObservation.Author;


        //Act
        var result = await userdataRepo.GetByIdAsync(expected.Id);

        //Assert
        Assert.NotNull(result);
        Assert.Equal(expected.Id,result.Id);
        Assert.Equal(expected.UserName, result.UserName);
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
}