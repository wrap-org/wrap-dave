using DAVE.Models;

namespace DAVE.UnitTests;

public class CheckIfAllGivenTests
{
    [Fact]
    public void CheckIfAllGiven_Given_ShouldPass()
    {
        string[] currentValues = ["Value 1", "Value 2"];
        string[] mustBeOneOfTheseValues = ["Yes", "Value 2", "Something Else", "Value 1" ];

        var check = new CheckIfAllGiven(0, string.Empty, currentValues, [], string.Empty, 2, mustBeOneOfTheseValues);

        Assert.True(check.Pass);
    }

    [Fact]
    public void CheckIfAllGiven_OneNotGiven_ShouldFail()
    {
        string[] currentValues = ["Value 1", "Value A"];
        string[] mustBeOneOfTheseValues = ["Yes", "Value 2", "Something Else", "Value 1" ];

        var check = new CheckIfAllGiven(0, string.Empty, currentValues, [], string.Empty, 2, mustBeOneOfTheseValues);

        Assert.False(check.Pass);
    }

    [Fact]
    public void CheckIfAllGiven_OneEmpty_ShouldFail()
    {
        string[] currentValues = ["Value 1", string.Empty];
        string[] mustBeOneOfTheseValues = ["Yes", "Value 2", "Something Else", "Value 1" ];

        var check = new CheckIfAllGiven(0, string.Empty, currentValues, [], string.Empty, 2, mustBeOneOfTheseValues);

        Assert.False(check.Pass);
    }

    [Fact]
    public void CheckIfAllGiven_NothingGiven_ShouldFail()
    {
        string[] currentValues = [];
        string[] mustBeOneOfTheseValues = ["Yes", "Value 2", "Something Else", "Value 1" ];

        var check = new CheckIfAllGiven(0, string.Empty, currentValues, [], string.Empty, 2, mustBeOneOfTheseValues);

        Assert.False(check.Pass);
    }

    [Fact]
    public void CheckIfAllGiven_TrailingSpaceInGivenValue_ShouldPass()
    {
        // WRAP's 27-Mar-26 template stores the frequency option as "Weekly " (MultiChoiceAnswers!A151)
        string[] currentValues = ["Direct measurement", "Weekly "];
        string[] mustBeOneOfTheseValues = ["Direct measurement", "Weekly", "Monthly"];

        var check = new CheckIfAllGiven(0, string.Empty, currentValues, [], string.Empty, 2, mustBeOneOfTheseValues);

        Assert.True(check.Pass);
    }

    [Fact]
    public void CheckIfAllGiven_PreviousAllGiven_ShouldShowAll()
    {
        string[] mustBeOneOfTheseValues = ["Direct measurement", "Weekly", "Monthly"];

        var check = new CheckIfAllGiven(0, string.Empty, ["Direct measurement", "Weekly"], ["Direct measurement", "Monthly"],
            string.Empty, 2, mustBeOneOfTheseValues);

        Assert.Equal("All Direct measurement/Weekly/Monthly", check.Previous);
    }

    [Fact]
    public void CheckIfAllGiven_PreviousOneMissing_ShouldShowCount()
    {
        string[] mustBeOneOfTheseValues = ["Direct measurement", "Weekly", "Monthly"];

        var check = new CheckIfAllGiven(0, string.Empty, ["Direct measurement", "Weekly"], ["Direct measurement", ""],
            string.Empty, 2, mustBeOneOfTheseValues);

        Assert.Equal("1 missing", check.Previous);
    }
}
