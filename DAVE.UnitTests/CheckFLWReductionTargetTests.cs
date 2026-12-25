using DAVE.Models;

namespace DAVE.UnitTests;

public class CheckFLWReductionTargetTests
{
    [Fact]
    public void ValidTargetYear_ShouldPass()
    {
        var target = "Yes, currently active";
        var targetForm = "Year on year target (no fixed baseline/target)";
        var baselineYear = "2025";
        var targetYear = "2026";
        var percentage = "No waste (0%) sent to landfill";

        var check = new CheckFLWReductionTarget(
            0,
            string.Empty,
            target,
            string.Empty,
            targetForm,
            baselineYear,
            targetYear,
            percentage,
            string.Empty);

        Assert.True(check.Pass);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("2")]
    [InlineData("20")]
    [InlineData("202")]
    public void MissingOrInvalidTargetYear_ShouldFail(string? targetYear)
    {
        var target = "Yes, currently active";
        var targetForm = "Year on year target (no fixed baseline/target)";
        var baselineYear = "2025";
        var percentage = "No waste (0%) sent to landfill";

        var check = new CheckFLWReductionTarget(
            0,
            string.Empty,
            target,
            string.Empty,
            targetForm,
            baselineYear,
            targetYear!,
            percentage,
            string.Empty);

        Assert.False(check.Pass);
    }
}
