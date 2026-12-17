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
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var heading = Page.Locator("h2");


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

        //Assert
        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs/3");

        var heading = Page.Locator("h2");
        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToHaveTextAsync("Wendell Ballan Observations");
    }

    [Fact]
    public async Task Does_Display_Observation()
    {
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var userRedirectLink =  Page.GetByRole(AriaRole.Link, new() {Name = "Wendell Ballan"}).First;

        await Expect(userRedirectLink).ToHaveAttributeAsync("href", "/obs/3");
        await Expect(Page.GetByText("Large white heron in a wet meadow. Yellow bill, black legs.")).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Does_Display_Proposals()
    {
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var proposals = Page.Locator("#proposalList");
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
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var comments = Page.Locator("#commentList");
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
        await Page.GotoAsync(BaseUrl + "/ob/4");

        var missing_proposal_text = Page.Locator("em").First;
        await Expect(missing_proposal_text).ToHaveTextAsync("There are no proposals so far.");
    }

    [Fact]
    public async Task Does_Display_Missing_Text_On_Comments()
    {
        await Page.GotoAsync(BaseUrl + "/ob/4");

        var missing_proposal_text = Page.Locator("em").Nth(1);
        await Expect(missing_proposal_text).ToHaveTextAsync("There are no comments so far.");
    }

    [Fact]
    public async Task DetailPage_With_Invalid_ObservationId()
    {
        var response = await Page.GotoAsync(BaseUrl + "/ob/9999999999");

        Assert.NotNull(response);
        Assert.Equal(404, response.Status);
    }

    [Fact]
    public async Task Missing_ObservationId_Should_Redirect_To_PublicPage()
    {
        await Page.GotoAsync(BaseUrl + "/ob");

        await Expect(Page).ToHaveURLAsync(BaseUrl + "/obs");
        
    }

    //----- TESTs FOR COMMENT CREATION -----
    [Fact]
    public async Task Does_NOT_display_PostComment_SubmitButton_When_Not_Logged_In()
    {
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var commentSubmitButton = Page
            .Locator("#commentInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Comment" });

        await Expect(commentSubmitButton).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Does_display_PostComment_SubmitButton_When_Logged_In()
    {
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var commentSubmitButton = Page
            .Locator("#commentInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Comment" });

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

        //Assert
        var comments = Page.Locator("#commentList");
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
        await commentTextArea.FillAsync("This is a test comment!");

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
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var proposalSubmitButton = Page
            .Locator("#proposalInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Proposal" });

        await Expect(proposalSubmitButton).ToHaveCountAsync(0);
    }

    [Fact]
    public async Task Does_display_PostProposal_SubmitButton_When_Logged_In()
    {
        await Login_To_Test_Account();
        await Page.GotoAsync(BaseUrl + "/ob/3");

        var proposalSubmitButton = Page
            .Locator("#proposalInputBox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Proposal" });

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

        //Assert
        var proposals = Page.Locator("#proposalList");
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
