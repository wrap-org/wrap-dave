using DAVE.Models;

namespace DAVE.UnitTests;

public class CheckNotMatchTests
{
    private static readonly string[] SoldDestinations =
        ["Too Good To Go", "TGTG", "third party apps", "Staff sales", "Staff shop", "in-store discount", "yellow sticker"];

    private static readonly string[] NoTargetAnswers =
        ["No, but we are currently working on this", "No, but we plan to work on this next year", "No"];

    [Fact]
    public void CheckNotMatch_NoteNamesNoListedTerm_ShouldPass()
    {
        var check = new CheckNotMatch(0, string.Empty, "FareShare and Company Shop", null, SoldDestinations, string.Empty);

        Assert.True(check.Pass);
    }

    [Fact]
    public void CheckNotMatch_NoteNamesListedTerm_ShouldFail()
    {
        var check = new CheckNotMatch(0, string.Empty, "Surplus sold through Too Good To Go", null, SoldDestinations, string.Empty);

        Assert.False(check.Pass);
    }

    [Fact]
    public void CheckNotMatch_NoteNamesListedTermInOtherCase_ShouldFail()
    {
        var check = new CheckNotMatch(0, string.Empty, "some via tgtg", null, SoldDestinations, string.Empty);

        Assert.False(check.Pass);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void CheckNotMatch_NothingGiven_ShouldPass(string? current)
    {
        var check = new CheckNotMatch(0, string.Empty, current, null, SoldDestinations, string.Empty);

        Assert.True(check.Pass);
    }

    [Fact]
    public void CheckNotMatch_TargetYes_ShouldPass()
    {
        var check = new CheckNotMatch(0, string.Empty, "Yes", null, NoTargetAnswers, string.Empty);

        Assert.True(check.Pass);
    }

    [Theory]
    [InlineData("No")]
    [InlineData("No, but we plan to work on this next year")]
    public void CheckNotMatch_TargetNo_ShouldFail(string current)
    {
        var check = new CheckNotMatch(0, string.Empty, current, null, NoTargetAnswers, string.Empty);

        Assert.False(check.Pass);
    }
}
