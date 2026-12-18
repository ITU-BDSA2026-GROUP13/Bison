using Microsoft.AspNetCore.Http;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Bison.Tests.E2E;

//To run test locally must start server on the E2E profile run command:
//------------------> dotnet run -lp E2E <-----------------------
//in the Bison.razor project folder

[Collection("E2E")]
public class ObservationDetailPageTest : MockDatabaseSetup
{
    private readonly string BaseUrl = "http://localhost:5274"; // Currently http, due to paywright permissions. (UPDATE LATER)


    public async Task Login_To_Test_Account()
    {
        await Page.GotoAsync(BaseUrl + "/Identity/Account/Login");
        await Page.GetByLabel("Email").FillAsync(E2ETestEmail);
        await Page.GetByLabel("Password").FillAsync(E2ETestPassword);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Log in" }).ClickAsync();
        await Expect(Page.Locator("div.body #logout")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Can_Go_To_ObservationDetailPage_Through_URL()
    {
        // Arrange
        string finalUrl = BaseUrl + "/ob/3";

        // Act
        await Page.GotoAsync(finalUrl);

        var heading = Page.Locator("h2");

        // Assert
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/ob/3");
        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToHaveTextAsync("Observation");
    }

    [Fact]
    public async Task Author_Link_Redirects_To_Correct_UserTimeline()
    {
        //Arrange
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var userRedirectLink =  Page.GetByRole(AriaRole.Link, new() {Name = "Wendell Ballan"}).First;
        await Expect(userRedirectLink).ToBeVisibleAsync();

        //Act
        await userRedirectLink.ClickAsync();

        var heading = Page.Locator("h2");

        //Assert
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs/3");

        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToHaveTextAsync("Wendell Ballan Observations");
    }

    [Fact]
    public async Task Does_Display_Observation()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var userRedirectLink =  Page.GetByRole(AriaRole.Link, new() {Name = "Wendell Ballan"}).First;

        // Assert
        await Expect(userRedirectLink).ToHaveAttributeAsync("href", "/obs/3");
        await Expect(Page.GetByText("Large white heron in a wet meadow. Yellow bill, black legs.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Does_Display_Proposals()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var proposals = Page.Locator("#proposalList");

        // Assert
        await Expect(proposals).ToBeVisibleAsync();
        await Expect(proposals.Locator("li")).ToHaveCountAsync(2);
        await Expect(proposals.GetByText("Silkehejre")).ToBeVisibleAsync();
        await Expect(proposals.GetByText("Sølvhejre")).ToBeVisibleAsync();
        await Expect(proposals.GetByRole(AriaRole.Link, new() { Name = "Roger Histand" })).ToHaveAttributeAsync("href", "/obs/1");
        await Expect(proposals.GetByRole(AriaRole.Link, new() { Name = "Nathan Sirmon" })).ToHaveAttributeAsync("href", "/obs/4");
    }

    [Fact]
    public async Task Does_Display_Comments()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var comments = Page.Locator("#commentList");

        // Assert
        await Expect(comments).ToBeVisibleAsync();
        await Expect(comments.Locator("li")).ToHaveCountAsync(2);
        await Expect(comments.GetByText("Do you have a photo? Size is hard to judge at distance.")).ToBeVisibleAsync();
        await Expect(comments.GetByText("Only a blurry one. It looked bigger than a grey heron.")).ToBeVisibleAsync();
        await Expect(comments.GetByRole(AriaRole.Link, new() { Name = "Roger Histand" })).ToHaveAttributeAsync("href", "/obs/1");
        await Expect(comments.GetByRole(AriaRole.Link, new() { Name = "Wendell Ballan" })).ToHaveAttributeAsync("href", "/obs/3");
    }

    [Fact]
    public async Task Does_Display_Missing_Text_On_Proposals()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/4");

        // Act
        var missing_proposal_text = Page.Locator("em").First;

        // Assert
        await Expect(missing_proposal_text).ToHaveTextAsync("There are no proposals so far.");
    }

    [Fact]
    public async Task Does_Display_Missing_Text_On_Comments()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/4");

        // Act
        var missing_comment_text = Page.Locator("em").Nth(1);

        // Assert
        await Expect(missing_comment_text).ToHaveTextAsync("There are no comments so far.");
    }

    [Fact]
    public async Task DetailPage_With_Invalid_ObservationId()
    {
        // Arrange
        string invalidObservationId = "9999999999"; 

        // Act
        var response = await Page.GotoAsync(BaseUrl + "/ob/" + invalidObservationId);

        // Assert
        Assert.NotNull(response);
        Assert.Equal(404, response.Status);
    }

    [Fact]
    public async Task Missing_ObservationId_Should_Redirect_To_PublicPage()
    {
        // Arrange + Act
        await Page.GotoAsync(BaseUrl + "/ob");

        // Assert
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs");
    }


    //----- TESTs FOR OBSERVATION CREATION -----
    [Fact]
    public async Task Does_NOT_display_PostObservation_SubmitButton_When_Not_Logged_In()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/obs");

        // Act
        var observationSubmitButton = Page
            .Locator(".observationbox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Observation" });

        // Assert
        await Expect(observationSubmitButton).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Does_display_PostObservation_SubmitButton_When_Logged_In()
    {
        // Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/obs");

        // Act
        var observationSubmitButton = Page
            .Locator(".observationbox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Observation" });

        // Assert
        await Expect(observationSubmitButton).ToBeVisibleAsync();
    }
    
    [Fact]
    public async Task Should_Add_Observation_On_Submit_Button()
    {
        //Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/obs");

        var taxonSelector = Page.Locator(".observationbox").Locator("#NewObservation_TaxonId");
        await taxonSelector.SelectOptionAsync(new SelectOptionValue { Index = 1 });

        var observationTextArea = Page.Locator(".observationbox").Locator("#NewObservation_ObservationText");
        await observationTextArea.FillAsync("This is a test observation!");

        var observationSubmitButton = Page
            .Locator(".observationbox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Observation" });

        var observations = Page.Locator("#messagelist");

        //Act
        await observationSubmitButton.ClickAsync();

        //Assert
        await Expect(observations).ToBeVisibleAsync();
        await Expect(observations.GetByText("This is a test observation!")).ToBeVisibleAsync();
        await Expect(observations.GetByRole(AriaRole.Link, new() { Name = E2ETestUsername })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Prevent_Addition_Of_Observation_When_Empty()
    {
        //Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/obs");

        var observationTextArea = Page.Locator(".observationbox").Locator("#NewObservation_ObservationText");
        await observationTextArea.FillAsync("");

        var observationSubmitButton = Page
            .Locator(".observationbox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Observation" });


        var observations = Page.Locator("#messagelist");

        //Act
        await observationSubmitButton.ClickAsync();

        //Assert
        await Expect(observations).ToBeVisibleAsync();
        await Expect(observations.GetByRole(AriaRole.Link, new() { Name = E2ETestUsername })).Not.ToBeVisibleAsync();
    }


    //----- TESTs FOR COMMENT CREATION -----
    [Fact]
    public async Task Does_NOT_display_PostComment_SubmitButton_When_Not_Logged_In()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var commentSubmitButton = Page
            .Locator("#commentInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Comment" });

        // Assert
        await Expect(commentSubmitButton).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Does_display_PostComment_SubmitButton_When_Logged_In()
    {
        // Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var commentSubmitButton = Page
            .Locator("#commentInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Comment" });

        // Assert
        await Expect(commentSubmitButton).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Add_Comment_On_Submit_Button()
    {
        //Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var commentTextArea = Page.Locator("#commentInputBox").Locator("textarea");
        await commentTextArea.FillAsync("This is a test comment!");

        //Act
        var commentSubmitButton = Page
            .Locator("#commentInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Comment" });
        await Expect(commentSubmitButton).ToBeVisibleAsync();
        await commentSubmitButton.ClickAsync();

        var comments = Page.Locator("#commentList");

        //Assert
        await Expect(comments).ToBeVisibleAsync();
        await Expect(comments.Locator("li")).ToHaveCountAsync(3);
        await Expect(comments.GetByText("This is a test comment")).ToBeVisibleAsync();
        await Expect(comments.GetByRole(AriaRole.Link, new() { Name = E2ETestUsername })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Prevent_Addition_Of_Comment_When_Textarea_Empty()
    {
        //Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var commentTextArea = Page.Locator("#commentInputBox").Locator("textarea");
        await commentTextArea.FillAsync("");

        //Act
        var commentSubmitButton = Page
            .Locator("#commentInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Comment" });
        await Expect(commentSubmitButton).ToBeVisibleAsync();
        await commentSubmitButton.ClickAsync();

        //Assert
        bool isMissingValue = await commentTextArea.EvaluateAsync<bool>("area => area.validity.valueMissing"); //https://developer.mozilla.org/en-US/docs/Web/API/ValidityState/valueMissing
        Assert.True(isMissingValue);
    }


    //----- TESTs FOR PROPOSAL CREATION -----
    [Fact]
    public async Task Does_NOT_display_PostProposal_SubmitButton_When_Not_Logged_In()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var proposalSubmitButton = Page
            .Locator("#proposalInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Proposal" });

        // Assert
        await Expect(proposalSubmitButton).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Does_display_PostProposal_SubmitButton_When_Logged_In()
    {
        // Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        // Act
        var proposalSubmitButton = Page
            .Locator("#proposalInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Proposal" });

        // Assert
        await Expect(proposalSubmitButton).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Add_Proposal_On_Submit_Button()
    {
        //Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var taxonSelector = Page.Locator("#proposalInputBox").Locator("select");
        await taxonSelector.SelectOptionAsync(new SelectOptionValue { Index = 1 }); 

        //Act
        var proposalSubmitButton = Page
            .Locator("#proposalInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Proposal" });
        await Expect(proposalSubmitButton).ToBeVisibleAsync();
        await proposalSubmitButton.ClickAsync();

        var proposals = Page.Locator("#proposalList");

        //Assert
        await Expect(proposals).ToBeVisibleAsync();
        await Expect(proposals.Locator("li")).ToHaveCountAsync(3);
        await Expect(proposals.GetByText("Amerikansk rørdrum")).ToBeVisibleAsync();
        await Expect(proposals.GetByRole(AriaRole.Link, new() { Name = E2ETestUsername })).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Should_Prevent_Addition_Of_Proposal_When_TaxonSelect_Empty()
    {
        //Arrange
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var taxonSelector = Page.Locator("#proposalInputBox").Locator("select");

        //Act
        var proposalSubmitButton = Page
            .Locator("#proposalInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Proposal" });
        await Expect(proposalSubmitButton).ToBeVisibleAsync();
        await proposalSubmitButton.ClickAsync();

        //Assert
        bool isMissingValue = await taxonSelector.EvaluateAsync<bool>("area => area.validity.valueMissing");
        Assert.True(isMissingValue);
    }



}
