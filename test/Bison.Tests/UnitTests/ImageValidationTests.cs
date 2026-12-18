namespace Bison.Tests.UnitTests;

using Bison.Razor.Pages;

public class ImageValidationTests
{
    const long Limit = 15 * 1024 * 1024;

    [Theory]
    [InlineData("heron.jpg", 1000, true)]
    [InlineData("heron.jpeg", 1000, true)]
    [InlineData("HERON.PNG", 1000, true)]            // upper case
    [InlineData("heron.gif", 1000, false)]
    [InlineData("heron.jpg.exe", 1000, false)]       // double extension
    [InlineData("heron", 1000, false)]               // no extension
    [InlineData("heron.jpg", Limit, true)]           // exactly at the limit
    [InlineData("heron.jpg", Limit + 1, false)]      // one byte over
    public void IsValidImage_FollowsTheRules(string fileName, long length, bool expected)
    {
        // Act
        var result = ObservationFormPageModel.IsValidImage(fileName, length);

        // Assert
        Assert.Equal(expected, result);
    }
}