using System.Text.Json;
using DAVE.Cli;
using DAVE.Models;
using DAVE.ViewModels;

namespace DAVE.UnitTests;

/// <summary>
/// An inventory period date that is blank, or is not a date, fails the period checks and stops none of the others
/// </summary>
public class UnreadableDateTests
{
    private const int TwelveMonths = 3;
    private const int Continuous = 4;

    private const string TwelveMonthsQuery = "Rows 17/18: Inventory period must cover 12 months (one year). Please resubmit your data for a 12 month period or advise why it is not possible to do so.";
    private const string ContinuousQuery = "Rows 17/18: The 12 month period should be continuous from your previous submission. Please ensure there is no gap in reporting or double counting by having an overlap. Please resubmit your data such that it is continuous from your last submission or advise why it is not possible to do so?";

    private static readonly string Start2025 = $"{new DateTime(2025, 1, 1):d}";
    private static readonly string End2025 = $"{new DateTime(2025, 12, 31):d}";
    private static readonly string Start2024 = $"{new DateTime(2024, 1, 1):d}";
    private static readonly string End2024 = $"{new DateTime(2024, 12, 31):d}";

    // What a signatory leaves in a date cell that is not a date, and what the grid shows for it. A null is an empty cell
    public static readonly TheoryData<string?, string> NotADate = new()
    {
        { null, "(blank)" },
        { "", "(blank)" },
        { "   ", "(blank)" },
        { "2024", "2024" },
        { "FY 2024", "FY 2024" },
        { "12/31/2024", "12/31/2024" },
        { "N/A", "N/A" },
        { "TBC", "TBC" },
    };

    private static DataCaptureSpreadsheet Current(string cell, string? held) =>
        new(DataCaptureSheetBuilder.Current().Set(cell, held ?? (object)DBNull.Value).Build());

    private static DataCaptureSpreadsheet Previous(string cell, string? held) =>
        new(DataCaptureSheetBuilder.Previous().Set(cell, held ?? (object)DBNull.Value).Build());

    private static readonly DataCaptureSpreadsheet CleanCurrent = new(DataCaptureSheetBuilder.Current().Build());
    private static readonly DataCaptureSpreadsheet CleanPrevious = new(DataCaptureSheetBuilder.Previous().Build());

    [Theory]
    [MemberData(nameof(NotADate))]
    public void StartNotADate_FailsTwelveMonths_WithItsQuery_AndShowsWhatTheCellHolds(string? held, string shown)
    {
        var checks = CheckSet.All(Current("C17", held), null);

        Assert.Equal(43, checks.Count);
        Assert.False(checks[TwelveMonths].Pass);
        Assert.Equal(TwelveMonthsQuery, checks[TwelveMonths].QueryMessage);
        Assert.Equal($"{shown}-{End2025}", checks[TwelveMonths].Current);
    }

    [Theory]
    [MemberData(nameof(NotADate))]
    public void EndNotADate_FailsTwelveMonths_WithItsQuery_AndShowsWhatTheCellHolds(string? held, string shown)
    {
        var checks = CheckSet.All(Current("C18", held), null);

        Assert.Equal(43, checks.Count);
        Assert.False(checks[TwelveMonths].Pass);
        Assert.Equal(TwelveMonthsQuery, checks[TwelveMonths].QueryMessage);
        Assert.Equal($"{Start2025}-{shown}", checks[TwelveMonths].Current);
    }

    [Fact]
    public void BothDatesBlank_FailsTwelveMonths_AndShowsBothBlank()
    {
        var sheet = new DataCaptureSpreadsheet(DataCaptureSheetBuilder.Current().Set("C17", DBNull.Value).Set("C18", DBNull.Value).Build());

        var check = CheckSet.All(sheet, null)[TwelveMonths];

        Assert.False(check.Pass);
        Assert.Equal("(blank)-(blank)", check.Current);
    }

    [Theory]
    [InlineData("C17")]
    [InlineData("C18")]
    public void DateNotADate_LeavesTheOtherChecksAsTheyWere(string cell)
    {
        var expected = CheckSet.All(CleanCurrent, CleanPrevious);
        var checks = CheckSet.All(Current(cell, "FY 2024"), CleanPrevious);

        Assert.Equal(43, checks.Count);
        for (var i = 0; i < checks.Count; i++)
        {
            if (i is TwelveMonths or Continuous)
                continue;

            Assert.Equal(
                (expected[i].GetType(), expected[i].Number, expected[i].Name, expected[i].Pass, expected[i].Current, expected[i].Previous, expected[i].QueryMessage),
                (checks[i].GetType(), checks[i].Number, checks[i].Name, checks[i].Pass, checks[i].Current, checks[i].Previous, checks[i].QueryMessage));
        }
    }

    [Theory]
    [MemberData(nameof(NotADate))]
    public void StartNotADate_WithPrevious_FailsContinuous_WithItsQuery(string? held, string shown)
    {
        var check = CheckSet.All(Current("C17", held), CleanPrevious)[Continuous];

        Assert.False(check.Pass);
        Assert.Equal(ContinuousQuery, check.QueryMessage);
        Assert.Equal($"{shown}-{End2025}", check.Current);
        Assert.Equal($"{Start2024}-{End2024}", check.Previous);
    }

    [Theory]
    [MemberData(nameof(NotADate))]
    public void EndNotADate_WithPrevious_FailsContinuous(string? held, string shown)
    {
        var check = CheckSet.All(Current("C18", held), CleanPrevious)[Continuous];

        Assert.False(check.Pass);
        Assert.Equal($"{Start2025}-{shown}", check.Current);
    }

    [Theory]
    [MemberData(nameof(NotADate))]
    public void StartNotADate_NoPrevious_PassesContinuous_AsWithAnyOtherSubmission(string? held, string shown)
    {
        var check = CheckSet.All(Current("C17", held), null)[Continuous];

        Assert.True(check.Pass);
        Assert.Equal($"{shown}-{End2025}", check.Current);
        Assert.Equal(string.Empty, check.Previous);
    }

    [Theory]
    [MemberData(nameof(NotADate))]
    public void PreviousStartNotADate_PassesContinuous_AsWithNoPrevious(string? held, string shown)
    {
        var check = CheckSet.All(CleanCurrent, Previous("C17", held))[Continuous];

        Assert.True(check.Pass);
        Assert.Equal($"{shown}-{End2024}", check.Previous);
    }

    [Theory]
    [MemberData(nameof(NotADate))]
    public void PreviousEndNotADate_PassesContinuous_AsWithNoPrevious(string? held, string shown)
    {
        var check = CheckSet.All(CleanCurrent, Previous("C18", held))[Continuous];

        Assert.True(check.Pass);
        Assert.Equal($"{Start2024}-{shown}", check.Previous);
    }

    [Fact]
    public void PreviousNotADate_PassesContinuous_EvenWhenThisYearsDatesAreNotDates()
    {
        var check = CheckSet.All(Current("C17", "TBC"), Previous("C18", "TBC"))[Continuous];

        Assert.True(check.Pass);
    }

    [Fact]
    public void PreviousNotADate_LeavesTheOtherChecksAsTheyWere()
    {
        var expected = CheckSet.All(CleanCurrent, CleanPrevious);
        var checks = CheckSet.All(CleanCurrent, Previous("C18", "N/A"));

        Assert.Equal(43, checks.Count);
        for (var i = 0; i < checks.Count; i++)
        {
            if (i is Continuous)
                continue;

            Assert.Equal(
                (expected[i].Number, expected[i].Name, expected[i].Pass, expected[i].Current, expected[i].Previous),
                (checks[i].Number, checks[i].Name, checks[i].Pass, checks[i].Current, checks[i].Previous));
        }
    }

    [Theory]
    [InlineData("01/01/2025")]
    [InlineData("1 January 2025")]
    [InlineData("01.01.2025")]
    [InlineData("01-01-2025")]
    [InlineData("Jan 2025")]
    [InlineData("2025-01-01")]
    public void StartTypedAsAUkDate_IsStillRead(string typed)
    {
        var checks = CheckSet.All(Current("C17", typed), CleanPrevious);

        Assert.True(checks[TwelveMonths].Pass);
        Assert.True(checks[Continuous].Pass);
        Assert.Equal($"{Start2025}-{End2025}", checks[TwelveMonths].Current);
    }

    [Fact]
    public void StartHeldAsADate_IsReadWhateverTheMachinesCulture()
    {
        var sheet = new DataCaptureSpreadsheet(DataCaptureSheetBuilder.Current()
            .Set("C17", new DateTime(2025, 1, 13))
            .Set("C18", new DateTime(2026, 1, 12))
            .Build());

        var culture = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            // a US desktop writes 13 January as 1/13/2025, which is not a date when read as en-GB
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("en-US");

            Assert.True(CheckSet.All(sheet, null)[TwelveMonths].Pass);
        }
        finally
        {
            System.Globalization.CultureInfo.CurrentCulture = culture;
        }
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("2024")]
    [InlineData("FY 2024")]
    [InlineData("N/A")]
    public void YearDisplay_IsEmpty_WhenTheStartIsNotADate(string? held)
    {
        Assert.Equal(string.Empty, MainWindowViewModel.YearOf(Current("C17", held)));
    }

    [Fact]
    public void YearDisplay_ShowsTheYearTheInventoryPeriodStartsIn()
    {
        Assert.Equal("2025", MainWindowViewModel.YearOf(CleanCurrent));
        Assert.Equal("2024", MainWindowViewModel.YearOf(CleanPrevious));
        Assert.Equal(string.Empty, MainWindowViewModel.YearOf(null));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("TBC")]
    public void SubmissionDateNotADate_StillLoadsTheSubmission_AndRunsEveryCheck(string? held)
    {
        var sheet = Current("C12", held);

        Assert.True(sheet.IsValid);
        Assert.Equal(43, CheckSet.All(sheet, null).Count);
    }

    [Fact]
    public void GetDate_ReadsADate_OrSaysWhatTheCellHolds()
    {
        Assert.Equal(new DateTime(2025, 1, 1), CleanCurrent.GetDate(DataFieldName.InventoryPeriodStart).Date);
        Assert.Null(Current("C17", "FY 2024").GetDate(DataFieldName.InventoryPeriodStart).Date);
        Assert.Equal("FY 2024", Current("C17", " FY 2024 ").GetDate(DataFieldName.InventoryPeriodStart).ToString());
        Assert.Equal("(blank)", Current("C17", null).GetDate(DataFieldName.InventoryPeriodStart).ToString());
    }

    [Fact]
    public void Report_ListsAll43Checks_WhenADateIsBlank()
    {
        var checks = CheckSet.All(Current("C17", null), null);
        var report = JsonDocument.Parse(CheckReport.ToJson("1.0.7", "abc1234", "/returns/current.xlsx", null, checks)).RootElement;
        var reported = report.GetProperty("checks").EnumerateArray().ToList();

        Assert.Equal(43, reported.Count);
        Assert.False(reported[TwelveMonths].GetProperty("passed").GetBoolean());
        Assert.Equal(TwelveMonthsQuery, reported[TwelveMonths].GetProperty("message").GetString());
        Assert.Equal($"(blank)-{End2025}", reported[TwelveMonths].GetProperty("current").GetString());
    }

    [Fact]
    public void Verify_ShowsAll43Results_WhenADateIsBlank()
    {
        var viewModel = new ResultsWindowViewModel(Current("C18", null), CleanPrevious);
        viewModel.Verify();

        Assert.Equal(43, viewModel.Results.Count);
        Assert.True(viewModel.IsEmailEnabled);
    }
}
