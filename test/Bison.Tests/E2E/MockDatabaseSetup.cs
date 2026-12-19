using Bison.Infrastructure.EFCore;
using Bison.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

//Alle test i en collection kører sekventielt, det er nødvendigt da de nu alle tilgår og kan ÆNDRE samme database.
[CollectionDefinition("E2E", DisableParallelization = true)]

public abstract class MockDatabaseSetup : PageTest
{
    protected string E2ETestEmail = "e2e-user@bison.test";
    protected string E2ETestPassword = "lars67!";
    protected string E2ETestUsername = "Lars";
    protected string E2ETestEmailForDeletionUser = "e2e-deletion@bison.test";
    protected string E2ETestPasswordForDeletionUser = "deletionLars67!";
    protected string E2ETestUsernameForDeletionUser = "deletionLars";
    protected string E2ETestEmailForAnonymizeUser = "e2e-anonymize@bison.test";
    protected string E2ETestPasswordForAnonymizeUser = "anonymizeLars67!";
    protected string E2ETestUsernameForAnonymizeUser = "anonymizeLars";
    
    protected readonly string BaseUrl = "http://localhost:5274"; // Currently http, due to paywright permissions. (UPDATE LATER)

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
            NormalizedUserName = E2ETestUsername.ToUpperInvariant(),
            Email = E2ETestEmail,
            NormalizedEmail = E2ETestEmail.ToUpperInvariant(),
            EmailConfirmed = true
        };
        var testUser2 = new Author
        {
            Id = "e2e-test-user-deletion",
            UserName = E2ETestUsernameForDeletionUser,
            NormalizedUserName = E2ETestUsernameForDeletionUser.ToUpperInvariant(),
            Email = E2ETestEmailForDeletionUser,
            NormalizedEmail = E2ETestEmailForDeletionUser.ToUpperInvariant(),
            EmailConfirmed = true
        };

        var testUser3 = new Author
        {
            Id = "e2e-test-user-anonymize",
            UserName = E2ETestUsernameForAnonymizeUser,
            NormalizedUserName = E2ETestUsernameForAnonymizeUser.ToUpperInvariant(),
            Email = E2ETestEmailForAnonymizeUser,
            NormalizedEmail = E2ETestEmailForAnonymizeUser.ToUpperInvariant(),
            EmailConfirmed = true
        };
        testUser.PasswordHash = new PasswordHasher<Author>().HashPassword(testUser, E2ETestPassword);
        testUser2.PasswordHash = new PasswordHasher<Author>().HashPassword(testUser2, E2ETestPasswordForDeletionUser);
        testUser3.PasswordHash = new PasswordHasher<Author>().HashPassword(testUser3, E2ETestPasswordForAnonymizeUser);
        context.Authors.Add(testUser);
        context.Authors.Add(testUser2);
        context.Authors.Add(testUser3);

        // One observation, comment and proposal each for the deletion and anonymize users.
        // The comment and proposal go on seeded observation 1 (by Roger Histand), so they
        // can be checked on that page after the user's own observation is deleted.
        var taxon = context.Taxons.Single(t => t.TaxonId == 26); // Fiskehejre
        var otherUsersObservation = context.Observations.Single(o => o.PostId == 1);

        // Each user's observation gets its own copy of the placeholder image, so deleting
        // one user's image never affects the other user's.
        CopyPlaceholderImage(projectDirectory, E2EImageFileForDeletionUser);
        CopyPlaceholderImage(projectDirectory, E2EImageFileForAnonymizeUser);

        AddPosts(context, testUser2, taxon, otherUsersObservation,
            E2EObservationTextForDeletionUser, E2ECommentTextForDeletionUser, E2EImageFileForDeletionUser);
        AddPosts(context, testUser3, taxon, otherUsersObservation,
            E2EObservationTextForAnonymizeUser, E2ECommentTextForAnonymizeUser, E2EImageFileForAnonymizeUser);

        context.SaveChanges();
    }

    protected string E2EObservationTextForDeletionUser = "Deletion user's heron by the harbour.";
    protected string E2ECommentTextForDeletionUser = "Deletion user's comment on the reeds heron.";
    protected string E2EObservationTextForAnonymizeUser = "Anonymize user's heron in the park.";
    protected string E2ECommentTextForAnonymizeUser = "Anonymize user's comment on the reeds heron.";

    // Image files in src/Bison.Razor/wwwroot/images (gitignored), served at /images/<name>.
    protected string E2EImageFileForDeletionUser = "e2e-deletion.png";
    protected string E2EImageFileForAnonymizeUser = "e2e-anonymize.png";
    protected string E2EImageLicense = "CC BY 4.0 (Attribution)";

    // Copies E2E/TestData/placeholder.png (a plain green square) into the app's image folder.
    private static void CopyPlaceholderImage(string projectDirectory, string fileName)
    {
        var source = Path.Combine(AppContext.BaseDirectory, "E2E", "TestData", "placeholder.png");
        var imagesDirectory = Path.Combine(projectDirectory, "wwwroot", "images");
        Directory.CreateDirectory(imagesDirectory);
        File.Copy(source, Path.Combine(imagesDirectory, fileName), overwrite: true);
    }

    private void AddPosts(BisonDBContext context, Author author, Taxon taxon,
        Observation otherUsersObservation, string observationText, string commentText, string imageFile)
    {
        var timeStamp = new DateTime(2026, 1, 1, 12, 0, 0);

        context.Observations.Add(new Observation
        {
            Author = author,
            Taxon = taxon,
            Location = "",
            Text = observationText,
            TimeStamp = timeStamp,
            ImageFile = imageFile,
            LicenseText = E2EImageLicense
        });
        context.Comments.Add(new Comment
        {
            Author = author,
            Observation = otherUsersObservation,
            Text = commentText,
            TimeStamp = timeStamp
        });
        context.Proposals.Add(new Proposal
        {
            Author = author,
            Observation = otherUsersObservation,
            Taxon = taxon,
            Text = "",
            TimeStamp = timeStamp
        });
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

    protected async Task LoginAsync(string email, string password)
    {
        await Page.GotoAsync(BaseUrl + "/Identity/Account/Login");
        await Page.GetByLabel("Email").FillAsync(email);
        await Page.GetByLabel("Password").FillAsync(password);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await Expect(Page.Locator("#logout")).ToBeVisibleAsync();
    }
}