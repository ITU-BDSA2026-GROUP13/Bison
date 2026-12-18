using Microsoft.AspNetCore.Http;
using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;

namespace Bison.Tests.E2E;

//To run test locally must start server on the E2E profile run command:
//------------------> dotnet run -lp E2E <-----------------------
//in the Bison.razor project folder

[Collection("E2E")]
public class ObservationStatisticsTest : MockDatabaseSetup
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
    public async Task Can_Go_To_ObservationStatisticsPage_Through_URL()
    {
        // Arrange
        string finalPageUrl = BaseUrl + "/stats";

        // Act
        await Page.GotoAsync(finalPageUrl);

        var heading = Page.Locator(".body").Locator("h1").First;

        // Assert
        await Expect(Page).ToHaveURLAsync(finalPageUrl);
        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToHaveTextAsync("Stats on spotted birds");
    }

    [Fact]
    public async Task Can_Go_To_ObservationStatisticsPage_Through_Navigation()
    {
        // Arrange
        string finalPageUrl = BaseUrl + "/stats";
        await Page.GotoAsync(BaseUrl + "/obs");
        
        // Act
        await Page.GetByRole(AriaRole.Button, new() { Name = "Statistics" }).ClickAsync();
        var heading = Page.Locator(".body").Locator("h1").First;

        // Assert
        await Expect(Page).ToHaveURLAsync(finalPageUrl);
        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToHaveTextAsync("Stats on spotted birds");
    }

    [Fact]
    public async Task Statistics_Actually_Appear()
    {
        // Arrange
        string finalPageUrl = BaseUrl + "/stats";
        await Page.GotoAsync(finalPageUrl);

        // Act
        var table = Page.Locator(".stats-table");
        var firstRow = table.Locator("tbody tr").First.Locator(".statBar-Label");

        // Assert
        await Expect(table).ToBeVisibleAsync();
        await Expect(firstRow).ToBeVisibleAsync();
    }

    [Fact]
    public async Task Can_Reach_Statistics_When_Logged_In()
    {
        // Arrange
        string finalPageUrl = BaseUrl + "/stats";
        await Login_To_Test_Account();

        // Act
        await Page.GetByRole(AriaRole.Button, new() { Name = "Statistics" }).ClickAsync();
        var heading = Page.Locator(".body").Locator("h1").First;

        // Assert
        await Expect(Page).ToHaveURLAsync(finalPageUrl);
        await Expect(heading).ToBeVisibleAsync();
        await Expect(heading).ToHaveTextAsync("Stats on spotted birds");
    }

    /*
    [Fact]
    public async Task Adding_Observation_Updates_Statistics()
    {
        // Arrange
        await Page.GotoAsync(baseUrl + "/stats");
        var fiskehejrePercentage = await Page.Locator(".stats-table").Locator("tbody tr").First.Locator(".statBar-Label").TextContentAsync();

        await Login_To_Test_Account();

        await Page.GotoAsync(BaseUrl + "/obs");

            var taxonSelector = Page.Locator(".observationbox").Locator("#NewObservation_TaxonId");
        await taxonSelector.SelectOptionAsync(new SelectOptionValue { Index = 6 }); // Selects "Fiskehejre"

        var observationTextArea = Page.Locator(".observationbox").Locator("#NewObservation_ObservationText");
        await observationTextArea.FillAsync("This is a test observation!");

        var observationSubmitButton = Page
            .Locator(".observationbox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Observation" });

        var observations = Page.Locator("#messagelist");

        //Act
        await observationSubmitButton.ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Statistics" }).ClickAsync();

        var table = Page.Locator(".stats-table");
        var firstRow = table.Locator("tbody tr").First.Locator(".statBar-Label");

        // Assert
        await Expect(table).ToBeVisibleAsync();
        Assert.NotEqual(fiskehejrePercentage, await firstRow.TextContentAsync());
    }
    */

    [Fact]
    public async Task Adding_Observation_Updates_Statistics()
    {
        // Arrange
        await Page.GotoAsync(BaseUrl + "/stats");

        var table = Page.Locator(".stats-table");
        var fiskehejreRow = table.Locator("tbody tr").Filter(new() { HasText = "Fiskehejre" });
        int countBefore = int.Parse(await fiskehejreRow.Locator("td").Nth(1).InnerTextAsync());

        await Login_To_Test_Account();

        await Page.GotoAsync(BaseUrl + "/obs");

        var taxonSelector = Page.Locator(".observationbox").Locator("#NewObservation_TaxonId");
        await taxonSelector.SelectOptionAsync(new SelectOptionValue { Index = 6 }); // Selects "Fiskehejre"

        var observationTextArea = Page.Locator(".observationbox").Locator("#NewObservation_ObservationText");
        await observationTextArea.FillAsync("This is a test observation!");

        var observationSubmitButton = Page
            .Locator(".observationbox")
            .GetByRole(AriaRole.Button, new() { Name = "Post Observation" });

        // Act
        await observationSubmitButton.ClickAsync();
        await Page.GotoAsync(BaseUrl + "/stats");

        // Assert
        int countAfter = int.Parse(await fiskehejreRow.Locator("td").Nth(1).InnerTextAsync());
        Assert.Equal(countBefore + 1, countAfter);
    }
}

