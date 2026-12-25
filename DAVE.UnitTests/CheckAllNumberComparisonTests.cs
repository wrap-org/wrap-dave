using DAVE.Models;

namespace DAVE.UnitTests;

public class CheckAllNumberComparisonTests
{
    [Fact]
    public void DataMatchesExactly_ShouldPass()
    {
        var current = new List<decimal>  { 0, 0, 10, 0, 20, 30 };
        var previous = new List<decimal> { 0, 0, 10, 0, 20, 30 };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal($"{previous.Count(x => x > 0)} values given", check.Previous);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Fact]
    public void DataWithinDifference_ShouldPass()
    {
        var current = new List<decimal>  { 0, 0, 100, 0, 200, 300 };
        var previous = new List<decimal> { 0, 0, 109, 0, 219, 328 };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal($"{previous.Count(x => x > 0)} values given", check.Previous);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Fact]
    public void DataMoreThanDifferenceButWithNotes_ShouldPass()
    {
        var note = "improved processes";

        var current = new List<decimal>  { 0, 0, 10, 0, 20, 30 };
        var previous = new List<decimal> { 0, 0, 12, 0, 25, 37 };
        var notes = new List<string> { string.Empty, string.Empty, note, string.Empty, note, note };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            notes,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal($"{previous.Count(x => x > 0)} values given", check.Previous);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Fact]
    public void DataSomeMoreThanDifferenceButWithNotes_ShouldPass()
    {
        var note = "improved processes";

        var current = new List<decimal>  { 0, 0, 10, 0, 20, 30 };
        var previous = new List<decimal> { 0, 0, 10, 0, 25, 35 };
        var notes = new List<string> { string.Empty, string.Empty, string.Empty, string.Empty, note, note };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            notes,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal($"{previous.Count(x => x > 0)} values given", check.Previous);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Fact]
    public void DataMoreThanDifferenceAndNoNotes_ShouldFail()
    {
        var current = new List<decimal>  { 0, 0, 10, 0, 20, 30 };
        var previous = new List<decimal> { 0, 0, 12, 0, 25, 37 };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.False(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal($"{previous.Count(x => x > 0)} values given", check.Previous);
        Assert.Equal("Comparison query message", check.QueryMessage);
    }

    [Fact]
    public void NoPrevious_ShouldPass()
    {
        var current = new List<decimal>  { 0, 0, 10, 0, 20, 30 };
        List<decimal>? previous = null;

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal("No previous sheet given", check.Previous);
    }

    [Fact]
    public void NoCurrentValuesGiven_ShouldFail()
    {
        var current = new List<decimal> { 0, 0, 0, 0, 0, 0 };
        var previous = new List<decimal>  { 0, 0, 10, 0, 20, 30 };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.False(check.Pass);
        Assert.Equal($"{current.Count(x => x > 0)} values given", check.Current);
        Assert.Equal($"{previous.Count(x => x > 0)} values given", check.Previous);
        Assert.Equal("Data missing query message", check.QueryMessage);
    }

    [Fact]
    public void CompareMultiplePairs_ShouldPass()
    {

        var current = new List<decimal> { 0m, 102m, 212m, 549m, 1099m };
        var previous = new List<decimal> { 0m, 100m, 200m, 500m, 1000m };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Fact]
    public void CompareZeroToAnything_ShouldFail()
    {
        var left = new List<decimal> { 0m };
        var right = new List<decimal> { 0.5m };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            left,
            right,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.False(check.Pass);
        Assert.Equal("Data missing query message", check.QueryMessage);
    }

    [Fact]
    public void CompareAnythingToZero_ShouldFail()
    {
        var left = new List<decimal> { 1m };
        var right = new List<decimal> { 0m };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            left,
            right,
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.False(check.Pass);
        Assert.Equal("1 values given", check.Current);
        Assert.Equal("0 values given", check.Previous);
        Assert.Equal("Comparison query message", check.QueryMessage);
    }

    [Fact]
    public void CompareMultiplePairsWithCustomPercentage_ShouldFail()
    {

        var current = new List<decimal> { 0m, 102m, 212m, 549m, 1099m };
        var previous = new List<decimal> { 0m, 100m, 200m, 500m, 1000m };

        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            current,
            previous,
            5,
            "Comparison query message",
            "Data missing query message");

        Assert.False(check.Pass);
        Assert.Equal("Comparison query message", check.QueryMessage);
    }

    // Rows 59-62: "Do you send material to this destination?" (column B) answered for every row
    private static CheckAllNumberComparison SurplusCheck(decimal[] current, decimal[]? previous, string[]? answers) =>
        new(0, string.Empty, current, previous, ["", "", "", ""], answers, 10,
            "Comparison query message", "Data missing query message");

    [Fact]
    public void AllZero_EveryRowAnsweredNo_ShouldPass()
    {
        var check = SurplusCheck([0, 0, 0, 0], null, ["No", "No", "No", "No"]);

        Assert.True(check.Pass);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Fact]
    public void AllZero_EveryRowAnsweredNo_WithStraySpacesAndCase_ShouldPass()
    {
        var check = SurplusCheck([0, 0, 0, 0], null, ["No ", "no", " NO", "No"]);

        Assert.True(check.Pass);
    }

    [Fact]
    public void AllZero_EveryRowAnsweredNo_ButLastYearHadTonnage_ShouldQueryTheChange()
    {
        var check = SurplusCheck([0, 0, 0, 0], [120, 0, 0, 0], ["No", "No", "No", "No"]);

        Assert.False(check.Pass);
        Assert.Equal("Comparison query message", check.QueryMessage);
    }

    [Fact]
    public void AllZero_OneRowAnsweredYes_ShouldQueryMissingData()
    {
        var check = SurplusCheck([0, 0, 0, 0], null, ["Yes", "No", "No", "No"]);

        Assert.False(check.Pass);
        Assert.Equal("Data missing query message", check.QueryMessage);
    }

    [Fact]
    public void AllZero_NoAnswersGiven_ShouldQueryMissingData()
    {
        var check = SurplusCheck([0, 0, 0, 0], null, ["", "", "", ""]);

        Assert.False(check.Pass);
        Assert.Equal("Data missing query message", check.QueryMessage);
    }

    // A destination used for the first time, or no longer used, is a change from or to zero: a note explains it
    [Theory]
    [InlineData(25, 0)]
    [InlineData(0, 25)]
    public void ChangeFromOrToZero_WithANote_ShouldPass(int current, int previous)
    {
        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            [current, 10],
            [previous, 10],
            ["started sending to anaerobic digestion", string.Empty],
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.True(check.Pass);
        Assert.Equal(string.Empty, check.QueryMessage);
    }

    [Theory]
    [InlineData(25, 0)]
    [InlineData(0, 25)]
    public void ChangeFromOrToZero_WithoutANote_ShouldQueryTheChange(int current, int previous)
    {
        var check = new CheckAllNumberComparison(
            0,
            string.Empty,
            [current, 10],
            [previous, 10],
            [string.Empty, string.Empty],
            10,
            "Comparison query message",
            "Data missing query message");

        Assert.False(check.Pass);
        Assert.Equal("Comparison query message", check.QueryMessage);
    }
}
