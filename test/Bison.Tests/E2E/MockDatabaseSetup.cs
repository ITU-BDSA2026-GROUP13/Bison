using Bison;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright.Xunit;

//Alle test i en collection kører sekventielt, det er nødvendigt da de nu alle tilgår og kan ÆNDRE samme database.
[CollectionDefinition("E2E", DisableParallelization = true)]

public abstract class MockDatabaseSetup : PageTest
{
    protected string E2ETestEmail = "e2e-user@bison.test";
    protected string E2ETestPassword = "lars67!";
    protected string E2ETestUsername = "Lars";

    public MockDatabaseSetup()
    {
        var projectDirectory = FindRazorProjectDirectory();
        var databasePath = Path.Combine(projectDirectory, "bison-e2e.db");
        var options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite(new SqliteConnectionStringBuilder
            {
                DataSource = databasePath,
                Pooling = false
            }.ToString())
            .Options;

        using var context = new BisonDBContext(options);
        context.Database.EnsureDeleted();
        context.Database.Migrate();
        DbInitializer.SeedDatabase(context);

        var testUser = new Author
        {
            Id = "e2e-test-user",
            UserName = E2ETestUsername,
            NormalizedUserName = "E2E-TEST-USER",
            Email = E2ETestEmail,
            NormalizedEmail = E2ETestEmail.ToUpperInvariant(),
            EmailConfirmed = true
        };
        testUser.PasswordHash = new PasswordHasher<Author>().HashPassword(testUser, E2ETestPassword);
        context.Authors.Add(testUser);
        context.SaveChanges();
    }

    private static string FindRazorProjectDirectory()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            var projectDirectory = Path.Combine(directory.FullName, "src", "Bison.Razor");
            if (File.Exists(Path.Combine(projectDirectory, "Bison.Razor.csproj")))
            {
                return projectDirectory;
            }
        }

        throw new DirectoryNotFoundException("Could not find src/Bison.Razor");
    }
}