namespace Bison.Tests.E2E;

using Microsoft.Playwright;
using System.Text.RegularExpressions;

[Collection("E2E")]
public class AboutMePageTest : MockDatabaseSetup
{
    
    // Test for not logged-in users and "foreign" users (BROS GOTTA LOCK IN FRFR)
    [Fact]
    public async Task NotLoggedIn_RedirectsToLogin()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/obs");

        // Act
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user");

        // Assert
        await Expect(Page.GetByText(E2ETestEmail)).Not.ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/Identity/Account/Login"));
    }

    [Fact]
    public async Task OtherUsersPage_RedirectsToOwnPage()
    {
        // Arrange
        await LoginAsync(E2ETestEmail, E2ETestPassword);
        
        // Act
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-deletion");

        // Assert
        await Expect(Page.GetByText(E2ETestEmailForDeletionUser)).Not.ToBeVisibleAsync();
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/aboutme/e2e-test-user");
    }

    // Tests for showing the user's data
    [Fact]
    public async Task LoggedIn_ShowsPersonalData()
    {
        // Arrange
        await LoginAsync(E2ETestEmail, E2ETestPassword);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user");

        // Act
        var items = Page.Locator("#personal-data li");

        // Assert
        await Expect(items).ToContainTextAsync(new[]
        {
            "Id: e2e-test-user",
            "Username: " + E2ETestUsername,
            "Email: " + E2ETestEmail,
            "EmailConfirmed: True"
        });
    }

    [Fact]
    public async Task LoggedIn_ShowsObservations()
    {
        // Arrange
        await LoginAsync(E2ETestEmailForDeletionUser, E2ETestPasswordForDeletionUser);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-deletion");

        // Act
        var observations = Page.Locator("#messagelist");

        // Assert
        await Expect(observations).ToBeVisibleAsync();
        await Expect(observations.Locator("li")).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task LoggedIn_ShowsComments()
    {
        await LoginAsync(E2ETestEmailForDeletionUser, E2ETestPasswordForDeletionUser);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-deletion");

        // Act
        var comments = Page.Locator("#commentList");

        // Assert
        await Expect(comments).ToBeVisibleAsync();
        await Expect(comments.Locator("li")).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task LoggedIn_ShowsProposals()
    {
        await LoginAsync(E2ETestEmailForDeletionUser, E2ETestPasswordForDeletionUser);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-deletion");

        // Act
        var proposals = Page.Locator("#proposalList");

        // Assert
        await Expect(proposals).ToBeVisibleAsync();
        await Expect(proposals.Locator("li")).ToHaveCountAsync(1);
    }

    [Fact]
    public async Task NoPosts_ShowsEmptyMessages()
    {
        // Arrange
        await LoginAsync(E2ETestEmail, E2ETestPassword);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user");
        
        // Act
        var obSection = Page.Locator("em").First;
        var comSection = Page.Locator("em").Nth(1);
        var propSection = Page.Locator("em").Last;

        // Assert
        await Expect(obSection).ToBeVisibleAsync();
        await Expect(obSection).ToHaveTextAsync("You have not made any observations");
        await Expect(comSection).ToBeVisibleAsync();
        await Expect(comSection).ToHaveTextAsync("You have not made any comments");
        await Expect(propSection).ToBeVisibleAsync();
        await Expect(propSection).ToHaveTextAsync("You have not made any proposals");
    }
    
    // Tests for the "Forget Me!" dialog
    [Fact]
    public async Task ForgetMe_OpensDialog()
    {
        // Arrange
        await LoginAsync(E2ETestEmail, E2ETestPassword);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user");
        var forgetMeButton = Page.Locator("#forget-me-button");
        var forgetMeDialog = Page.Locator("#forget-me-dialog");

        // Act
        await forgetMeButton.ClickAsync();

        // Assert
        await Expect(forgetMeDialog).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Cancel_ClosesDialog()
    {
        // Arrange
        await LoginAsync(E2ETestEmail, E2ETestPassword);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user");
        var forgetMeButton = Page.Locator("#forget-me-button");
        var forgetMeDialog = Page.Locator("#forget-me-dialog");
        var cancelButtin = Page.Locator("#forget-me-cancel");

        // Act
        await forgetMeButton.ClickAsync();
        await cancelButtin.ClickAsync();

        // Assert
        await Expect(forgetMeDialog).Not.ToBeVisibleAsync();
    }

    // Tests for deleting and anonymizing data
    [Fact]
    public async Task DeleteEverything_LogsOutAndBlocksLogin()
    {
        // Arrange
        await LoginAsync(E2ETestEmailForDeletionUser, E2ETestPasswordForDeletionUser);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-deletion");

        var forgetMeButton = Page.Locator("#forget-me-button");
        var deleteButton = Page.Locator("#forget-me-deletion");

        // Act
        await forgetMeButton.ClickAsync();
        await deleteButton.ClickAsync();
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs");

        // Assert: the user is logged out
        await Expect(Page.Locator("#logout")).ToHaveCountAsync(0);
        await Expect(Page.Locator("#login")).ToBeVisibleAsync();

        // Assert: logging in with the same credentials fails
        await Page.GotoAsync(BaseUrl + "/Identity/Account/Login");
        await Page.GetByLabel("Email").FillAsync(E2ETestEmailForDeletionUser);
        await Page.GetByLabel("Password").FillAsync(E2ETestPasswordForDeletionUser);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();

        await Expect(Page.GetByText("Invalid login attempt.")).ToBeVisibleAsync();
        await Expect(Page.Locator("#logout")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task DeleteEverything_RemovesPosts()
    {
        // Arrange
        await LoginAsync(E2ETestEmailForDeletionUser, E2ETestPasswordForDeletionUser);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-deletion");

        // Find the user's own observation through its link, instead of hardcoding its id
        var observationLink = Page.GetByRole(AriaRole.Link, new() { Name = E2EObservationTextForDeletionUser });
        var observationUrl = BaseUrl + await observationLink.GetAttributeAsync("href");

        var forgetMeButton = Page.Locator("#forget-me-button");
        var deleteButton = Page.Locator("#forget-me-deletion");

        // Act
        await forgetMeButton.ClickAsync();
        await deleteButton.ClickAsync();
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs");

        // Assert: the user's own observation is gone, also from the public timeline
        await Expect(Page.GetByText(E2EObservationTextForDeletionUser)).ToHaveCountAsync(0);
        var observationPage = await Page.GotoAsync(observationUrl);
        Assert.Equal(404, observationPage!.Status);

        // Assert: the observation's picture is deleted from disk
        var image = await Page.APIRequest.GetAsync(BaseUrl + "/images/" + E2EImageFileForDeletionUser);
        Assert.Equal(404, image.Status);

        // Assert: the comment and proposal on another user's observation are gone, not anonymized
        await Page.GotoAsync(BaseUrl + "/ob/1");
        await Expect(Page.GetByText(E2ECommentTextForDeletionUser)).ToHaveCountAsync(0);
        await Expect(Page.GetByText(E2ETestUsernameForDeletionUser)).ToHaveCountAsync(0);
        await Expect(Page.GetByText("Deleted User")).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Anonymize_ShowsDeletedUserAndMaintainsPosts()
    {
        // Arrange
        await LoginAsync(E2ETestEmailForAnonymizeUser, E2ETestPasswordForAnonymizeUser);
        await Page.GotoAsync(BaseUrl + "/aboutme/e2e-test-user-anonymize");

        // Find the user's own observation through its link, instead of hardcoding its id
        var observationLink = Page.GetByRole(AriaRole.Link, new() { Name = E2EObservationTextForAnonymizeUser });
        var observationUrl = BaseUrl + await observationLink.GetAttributeAsync("href");

        var forgetMeButton = Page.Locator("#forget-me-button");
        var anonymizeButton = Page.Locator("#forget-me-anonymize");

        // Act
        await forgetMeButton.ClickAsync();
        await anonymizeButton.ClickAsync();
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs");

        // Assert: the user's own observation still exists, with "Deleted User" as author
        await Page.GotoAsync(observationUrl);
        var observation = Page.Locator("p", new() { HasText = E2EObservationTextForAnonymizeUser });
        await Expect(observation).ToBeVisibleAsync();
        await Expect(observation.Locator("strong")).ToHaveTextAsync("Deleted User");
        await Expect(Page.GetByText(E2ETestUsernameForAnonymizeUser)).ToHaveCountAsync(0);

        // Assert: the observation's picture and license are kept
        await Expect(Page.Locator(".observation-image-frame img")).ToBeVisibleAsync();
        await Expect(Page.Locator(".observation-image-license")).ToHaveTextAsync("License: " + E2EImageLicense);
        var image = await Page.APIRequest.GetAsync(BaseUrl + "/images/" + E2EImageFileForAnonymizeUser);
        Assert.Equal(200, image.Status);

        // Assert: the comment and proposal on another user's observation are kept, with "Deleted User" as author
        await Page.GotoAsync(BaseUrl + "/ob/1");
        var comment = Page.Locator("#commentList li", new() { HasText = E2ECommentTextForAnonymizeUser });
        await Expect(comment.Locator("strong")).ToHaveTextAsync("Deleted User");

        var proposal = Page.Locator("#proposalList li", new() { HasText = "Deleted User" });
        await Expect(proposal).ToHaveCountAsync(1);
        await Expect(proposal).ToContainTextAsync("Fiskehejre");
        await Expect(Page.GetByText(E2ETestUsernameForAnonymizeUser)).ToHaveCountAsync(0);
    }
}