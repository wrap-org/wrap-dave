using DAVE.Models;
using DAVE.ViewModels;

namespace DAVE.UnitTests;

public class CheckSetTests
{
    // The checks as ResultsWindowViewModel.Verify() registered them before they moved to CheckSet (main @ 9c8c6f6).
    //  Hard-coded so that moving or editing the registrations cannot silently reorder them.
    //  Numbers follow WRAP's data check list: 24, 29, 30 and 34 are covered by checks 25, 31 and 35, so they are not used
    private static readonly (Type Type, int Number, string Name)[] RegistrationOrder =
    [
        (typeof(CheckIfGiven), 6, "Company Name"),
        (typeof(CheckIfGiven), 7, "Annual Turnover"),
        (typeof(CheckNumberComparison), 8, "Annual Turnover Comparable?"),
        (typeof(CheckDateRange), 9, "Inventory 12 months"),
        (typeof(CheckDateRangeContinuous), 10, "Inventory Continuous"),
        (typeof(CheckMatch), 11, "United Kingdom"),
        (typeof(CheckIfGiven), 12, "Business Sector"),
        (typeof(CheckIfGiven), 13, "Lifecycle"),
        (typeof(CheckIfGiven), 14, "Sites Total"),
        (typeof(CheckIfGiven), 15, "Sites Covered"),
        (typeof(CheckIfGiven), 16, "Sites Contributing"),
        (typeof(CheckGreaterOrEqual<int>), 17, "Sites Covered Check"),
        (typeof(CheckGreaterOrEqual<int>), 18, "Sites Contributing Check"),
        (typeof(CheckSiteChange), 19, "Sites Changed"),
        (typeof(CheckSiteChange), 20, "Sites Covered Changed"),
        (typeof(CheckSiteChange), 21, "Sites Contributing Changed"),
        (typeof(CheckIfGiven), 22, "Tonnes of Food Produced"),
        (typeof(CheckNumberComparison), 23, "Tonnes of Food Changed?"),
        (typeof(CheckFoodPoMReported), 25, "Food PoM Reported"),
        (typeof(CheckHaFSBusiness), 26, "HaFS Business"),
        (typeof(CheckIfGiven), 27, "Packaging Weight"),
        (typeof(CheckMatch), 28, "Packaging Weight Excluded"),
        (typeof(CheckAllNumberComparison), 31, "FLW Data Changed and Provided?"),
        (typeof(CheckGreaterOrEqual<decimal>), 32, "Wastewater / Total FLW %"),
        (typeof(CheckNotMatch), 33, "Inedible = FLW"),
        (typeof(CheckAllNumberComparison), 35, "Material Sent Elsewhere Changed and Provided?"),
        (typeof(CheckNotMatch), 36, "Redistribution Notes"),
        (typeof(CheckNotMatch), 37, "Bio-redistribution Notes"),
        (typeof(CheckIfGiven), 38, "FLW Reduction Target?"),
        (typeof(CheckNotMatch), 39, "FLW Reduction Target: Yes?"),
        (typeof(CheckFLWReductionTarget), 40, "FLW Reduction Targets"),
        (typeof(CheckMatch), 41, "FLW Target Achieved?"),
        (typeof(CheckIfGiven), 42, "FLW Target Form?"),
        (typeof(CheckMatch), 43, "FLW Target Year-on-Year?"),
        (typeof(CheckIfGiven), 44, "FLW Progress"),
        (typeof(CheckFLWReductionEfforts), 45, "FLW Reduction Efforts"),
        (typeof(CheckIfAllGiven), 46, "Method & Frequency"),
        (typeof(CheckSiteExclusions), 47, "Site Exclusions"),
        (typeof(CheckSiteExclusions), 48, "Site Exclusion Reason"),
        (typeof(CheckIfGiven), 49, "Based on Principles?"),
        (typeof(CheckMatch), 50, "Principles: No/Unsure?"),
        (typeof(CheckDataSharing), 51, "Data Sharing"),
        (typeof(CheckMatch), 52, "Data Reporting"),
    ];

    private static readonly DataCaptureSpreadsheet CurrentSheet = new(DataCaptureSheetBuilder.Current().Build());
    private static readonly DataCaptureSpreadsheet PreviousSheet = new(DataCaptureSheetBuilder.Previous().Build());

    [Fact]
    public void All_WithPrevious_Returns43Checks_InRegistrationOrder()
    {
        var checks = CheckSet.All(CurrentSheet, PreviousSheet);

        Assert.Equal(43, checks.Count);
        Assert.Equal(RegistrationOrder, checks.Select(c => (c.GetType(), c.Number, c.Name)).ToArray());
    }

    [Fact]
    public void All_WithoutPrevious_Returns43Checks_InRegistrationOrder()
    {
        var checks = CheckSet.All(CurrentSheet, null);

        Assert.Equal(43, checks.Count);
        Assert.Equal(RegistrationOrder, checks.Select(c => (c.GetType(), c.Number, c.Name)).ToArray());
    }

    [Fact]
    public void Verify_ShowsTheSameResultsAsCheckSet()
    {
        var viewModel = new ResultsWindowViewModel(CurrentSheet, PreviousSheet);
        viewModel.Verify();

        var expected = CheckSet.All(CurrentSheet, PreviousSheet)
            .Select(c => (c.GetType(), c.Number, c.Name, c.Pass, c.Current, c.Previous, c.QueryMessage));
        var shown = viewModel.Results
            .Select(c => (c.GetType(), c.Number, c.Name, c.Pass, c.Current, c.Previous, c.QueryMessage));

        Assert.Equal(expected, shown);
    }
}
