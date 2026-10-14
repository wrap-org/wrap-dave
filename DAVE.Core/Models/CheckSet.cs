using System;
using System.Collections.Generic;

namespace DAVE.Models;

/// <summary>
/// The full set of submission checks DAVE runs, in the order they are shown in the results
/// </summary>
public static class CheckSet
{
    /// <summary>
    /// Constructs every check against a current submission and, optionally, the previous year's submission
    /// </summary>
    public static IReadOnlyList<CheckBase> All(DataCaptureSpreadsheet current, DataCaptureSpreadsheet? previous)
    {
        var checks = new List<CheckBase>();

        // ## Company Information
        checks.Add(new CheckIfGiven(6, "Company Name",     current.GetValue<string>(DataFieldName.CompanyName), previous?.GetValue<string>(DataFieldName.CompanyName), "Row 8: Incomplete response. Please confirm the Company Name to which the data capture sheet refers"));
        checks.Add(new CheckIfGiven(7, "Annual Turnover",  current.GetValue<string>(DataFieldName.AnnualTurnover), previous?.GetValue<string>(DataFieldName.AnnualTurnover), "Row 13: New requirement of updated form - Annual turnover missing. Please could you provide? This is required purely for categorising the size of the business and is not shared."));
        checks.Add(new CheckNumberComparison(8, "Annual Turnover Comparable?", current.GetValue<decimal>(DataFieldName.AnnualTurnover), previous?.GetValue<decimal>(DataFieldName.AnnualTurnover), 20, "Row 13: There appears to be a significant change in your turnover. Please clarify why this is the case.", true));

        // ## Scope of the FLW Inventory
        checks.Add(new CheckDateRange(9, "Inventory 12 months", current.GetValue<DateTime>(DataFieldName.InventoryPeriodStart), current.GetValue<DateTime>(DataFieldName.InventoryPeriodEnd), 5, "Rows 17/18: Inventory period must cover 12 months (one year). Please resubmit your data for a 12 month period or advise why it is not possible to do so."));
        checks.Add(new CheckDateRangeContinuous(10, "Inventory Continuous",
            current.GetValue<DateTime>(DataFieldName.InventoryPeriodStart),
            current.GetValue<DateTime>(DataFieldName.InventoryPeriodEnd),
            previous?.GetValue<DateTime>(DataFieldName.InventoryPeriodStart),
            previous?.GetValue<DateTime>(DataFieldName.InventoryPeriodEnd), 5,
            "Rows 17/18: The 12 month period should be continuous from your previous submission. Please ensure there is no gap in reporting or double counting by having an overlap. Please resubmit your data such that it is continuous from your last submission or advise why it is not possible to do so?"));
        checks.Add(new CheckMatch(11, "United Kingdom",     current.GetValue<string>(DataFieldName.Country), previous?.GetValue<string>(DataFieldName.Country), "United Kingdom", "Row 22: You have not selected 'United Kingdom' as the country in scope. Please provide more details/confirm this. If your data covers sites outside of the UK, for the purposes of the UK Food Waste Reduction Roadmap reporting, please submit a Data Capture sheet for UK sites only."));
        checks.Add(new CheckIfGiven(12, "Business Sector",  current.GetValue<string>(DataFieldName.Sector), previous?.GetValue<string>(DataFieldName.Sector), "Row 23: Incomplete response. Please advise on the business sector that you feel best fits your business from the drop-down list provided."));
        checks.Add(new CheckIfGiven(13, "Lifecycle",  current.GetValue<string>(DataFieldName.Lifecycle), previous?.GetValue<string>(DataFieldName.Lifecycle), "Row 24: Incomplete response. Please advise on the lifecycle stages under your control covered by your reporting e.g. direct operations (manufacturing, warehouses)."));
        checks.Add(new CheckIfGiven(14, "Sites Total",  current.GetValue<string>(DataFieldName.SitesTotal), previous?.GetValue<string>(DataFieldName.SitesTotal), "Row 26: Incomplete response. Please provide the total number of sites operated by your business in the geographical area of this report e.g. UK."));
        checks.Add(new CheckIfGiven(15, "Sites Covered",  current.GetValue<string>(DataFieldName.SitesTotal), previous?.GetValue<string>(DataFieldName.SitesTotal), "Row 27: Incomplete response. Please provide the number of sites covered by this report. This figure may differ from total number of sites if some sites have been excluded from reporting e.g. due to minimal food handling or food waste (e.g offices), out of reporting scope (e.g farms), outside organisational boundary (e.g franchise sites without operational control), not operational during reporting period (e.g. under construction, permanently closed)."));
        checks.Add(new CheckIfGiven(16, "Sites Contributing",  current.GetValue<string>(DataFieldName.SitesCovered), previous?.GetValue<string>(DataFieldName.SitesCovered), "Row 28: Incomplete response. Please provide the number of sites directly contributing data. This may differ from sites covered by report where sites are within the reporting boundary but do not contribute data due to missing data, incomplete measurement systems, data gaps, or insufficient data quality."));
        checks.Add(new CheckGreaterOrEqual<int>(17, "Sites Covered Check",
            current.GetValue<int>(DataFieldName.SitesTotal),
            current.GetValue<int>(DataFieldName.SitesCovered),
            "Rows 26-27: Sites covered by report (Row 27) exceeds total number of sites (Row 26). Total sites must be greater than or equal to sites covered by report."));
        checks.Add(new CheckGreaterOrEqual<int>(18, "Sites Contributing Check",
            current.GetValue<int>(DataFieldName.SitesCovered),
            current.GetValue<int>(DataFieldName.SitesContributing),
            "Rows 27-28: Sites contributing data (Row 28) exceeds sites covered by report (Row 27). Sites covered by report must be greater than or equal to sites contributing data."));
        checks.Add(new CheckSiteChange(19, "Sites Changed",
            current.GetValue<int>(DataFieldName.SitesTotal),
            previous?.GetValue<int>(DataFieldName.SitesTotal), "Row 26: A noticeable year-on-year change in total number of sites has been identified. Please ensure you have provided an explanation for this change (e.g. extending the scope of reporting, acquisitions, closing of sites, errors in previous submission.)"));
        checks.Add(new CheckSiteChange(20, "Sites Covered Changed",
            current.GetValue<int>(DataFieldName.SitesCovered),
            previous?.GetValue<int>(DataFieldName.SitesCovered), "Row 27: A significant year-on-year change in sites covered by report has been identified. Please ensure you have provided an explanation for this change (e.g. extending the scope of reporting, acquisitions, closing of sites, errors in previous submission.)"));
        checks.Add(new CheckSiteChange(21, "Sites Contributing Changed",
            current.GetValue<int>(DataFieldName.SitesContributing),
            previous?.GetValue<int>(DataFieldName.SitesContributing), "Row 28: A significant year-on-year change in sites directly contributing data has been identified. Please ensure you have provided an explanation for this change (e.g. improvements to data availability or quality, updated measurement systems, or changes in operations.)"));
        checks.Add(new CheckIfGiven(22, "Tonnes of Food Produced",
            current.GetValue<string>(DataFieldName.TonnesOfFoodProduced),
            previous?.GetValue<string>(DataFieldName.TonnesOfFoodProduced), "Row 29: Incomplete response. Please provide tonnes of food sold as intended / placed on the market. If this figure is not available, please explain why within your submission."));
        checks.Add(new CheckNumberComparison(23, "Tonnes of Food Changed?",
            current.GetValue<decimal>(DataFieldName.TonnesOfFoodProduced),
            previous?.GetValue<decimal>(DataFieldName.TonnesOfFoodProduced), 10,
            "Row 29: A significant change in the tonnes of food sold as intended / placed on the market has been identified. This may have also impacted your food waste as a % of food handled (FLW%, Row 50). Please ensure you have included an explanation for this change within your submission (Row 149) (e.g. business growth or contraction, aquisitions or divestments, changes to reporting boundary etc.)."));
        checks.Add(new CheckFoodPoMReported(25, "Food PoM Reported",   // Data Checks 24 & 25
            current.GetValue<decimal>(DataFieldName.TonnesOfFoodProduced),
            current.GetValue<string>(DataFieldName.UnitsProduced),
            previous?.GetValue<decimal>(DataFieldName.TonnesOfFoodProduced),
            previous?.GetValue<string>(DataFieldName.UnitsProduced),
            "Row 29-30: Food sold as intended / placed on the market must be reported in tonnes using Row 29.\nIf Row 29 is populated, please confirm that the value is in tonnes. If it is not tonnes, leave Row 29 blank and report the value and unit in Row 30 instead.\n"));
        checks.Add(new CheckHaFSBusiness(26, "HaFS Business",
            current.GetValue<string>(DataFieldName.Sector),
            current.GetValue<string>(DataFieldName.HaFSTotalAnnualCovers),
            previous?.GetValue<string>(DataFieldName.Sector),
            previous?.GetValue<string>(DataFieldName.HaFSTotalAnnualCovers),
            "Row 31: Incomplete response. As a food service and hospitality business, please provide your total annual number of covers for the reporting period."));
        checks.Add(new CheckIfGiven(27, "Packaging Weight",
            current.GetValue<string>(DataFieldName.PackagingWeight),
            previous?.GetValue<string>(DataFieldName.PackagingWeight),
            "Row 32: Incomplete response. Please indicate whether you have excluded packaging weight from the tonnage figures provided. \n\nPlease note that packaging weight should be excluded from the following tonnage values: food sold as intended (row 29), food waste destinations (rows 39-48) and other destinations (rows 59-62). \n\nIf you are able to estimate packaging weight within tonnages provided, please re-submit figures with packaging weight removed. Please advise if this estimate is based on product, business or sector knowledge?\nIf you are unable to estimate packaging weight, a 15% packaging weight assumption should be applied (WRAP industry estimate), however, more sector-specific packaging weight estimates are available.\n\nIt's also recommended that you explore ways to calculate a more robust figure excluding packaging weight (more guidance can be provided).",
            ["N/A"]));
        checks.Add(new CheckMatch(28, "Packaging Weight Excluded",
            current.GetValue<string>(DataFieldName.PackagingWeight),
            previous?.GetValue<string>(DataFieldName.PackagingWeight),
            "No",
            "Row 32: You have identified that packaging weight has not been excluded. Please note that packaging weight should be excluded from the following tonnage values: food sold as intended (row 29), food waste destinations (rows 39-48) and other destinations (rows 59-62). \n\nIf you are able to estimate packaging weight within tonnages provided, please re-submit figures with packaging weight removed. Please advise if this estimate is based on product, business or sector knowledge?\nIf you are unable to estimate packaging weight, a 15% packaging weight assumption should be applied (WRAP industry estimate), however, more sector-specific packaging weight estimates are available.\n\nIt's also recommended that you explore ways to calculate a more robust figure excluding packaging weight (more guidance can be provided).",
            false));

        // ## Data Summary
        checks.Add(new CheckAllNumberComparison(31, "FLW Data Changed and Provided?",    // Data Checks 29, 30 & 31
            current.GetValues<decimal>([39, 40, 41, 42, 43, 44, 45, 46, 47, 48], [3]),
            previous?.GetValues<decimal>([39, 40, 41, 42, 43, 44, 45, 46, 47, 48], [3]),
            current.GetValues<string>([39, 40, 41, 42, 43, 44, 45, 46, 47, 48], [5]),  // Notes - PASS if notes explain % diff greater than allowed
            10,
            "Rows 39-48: A significant year-on-year change in food waste destinations or total FLW has been identified. This may have also impacted your food waste as a % of food handled (FLW%, Row 50). Please ensure you have included an explanation for this change within the submission notes (Column E or Row 149) e.g. operational changes, expanding scope, updated methodology etc).",
            "Rows 39-48: One or more incomplete cells have been identified. Please complete Columns B, C and E and resubmit."));
        checks.Add(new CheckGreaterOrEqual<decimal>(32, "Wastewater / Total FLW %",
            0.10m * current.GetValue<decimal>(DataFieldName.TotalFLW),
            current.GetValue<decimal>(DataFieldName.SewerWastewaterTreatment),
            "Row 44: The tonnage of food waste sent to sewer / wastewater treatment has been identified as unusually high. Please review the tonnage provided and confirm the value reported is the food element (suspended solids/ sludge) contained within the wastewater and not the tonnage of wastewater treated (please include details in Column E)."));
        checks.Add(new CheckNotMatch(33, "Inedible = FLW",
            current.GetValue<string>(DataFieldName.FoodVsInediblePartsNotice),
            previous?.GetValue<string>(DataFieldName.FoodVsInediblePartsNotice),
            "Warning: estimate of food and inedible parts does not equal total FLW; please amend",
            "Rows 55-56: The total estimate of food and inedible parts does not equal the total FLW value in cell C49. Please review and amend."));
        checks.Add(new CheckAllNumberComparison(35, "Material Sent Elsewhere Changed and Provided?",   // Data Checks 34 & 35
            current.GetValues<decimal>([59, 60, 61, 62], [3]),
            previous?.GetValues<decimal>([59, 60, 61, 62], [3]),
            current.GetValues<string>([59, 60, 61, 62], [5]),  // Notes - PASS if notes explain % diff greater than allowed
            current.GetValues<string>([59, 60, 61, 62], [2]),  // "Do you send material to this destination?" - all "No" is not missing data
            10,
            "Rows 59-63: A significant year-on-year change in food sent to other destinations and / or total food sent to other destinations (food surplus) has been identified. This may have also impacted your food surplus as a % of food handled (% in Row 63). Please ensure you have included an explanation for this change within the submission notes (Column E or Row 149) e.g. operational changes, expanding scope, updated methodology etc).",
            "Rows 59-62: One or more incomplete cells have been identified. Please complete Columns B, C and E and resubmit."));
        checks.Add(new CheckNotMatch(36, "Redistribution Notes",
            current.GetValue<string>(DataFieldName.RedistributionNotes),
            previous?.GetValue<string>(DataFieldName.RedistributionNotes),
            ["Too Good To Go", "TGTG", "third party apps", "Staff sales", "Staff shop", "in-store discount", "yellow sticker"],
            "Row 59: The tonnage of surplus food sent to redistribution may contain food that has been sold and does not qualify as redistribution.\n\nTo note: Food that is sold at reduced price in-store (e.g. discounted 'yellow sticker' sales), through staff sales/shop, or via a food waste app such as Too Good To Go is out of scope and should be excluded. Food sold via any of these named destinations should be included in the food sold as intended / placed on the market figure (Row 29).\nIn the context of FLW prevention, only include redistributed surplus food where the food would otherwise have ended up as FLW, or would have been sent to one of the Other Destinations. This may include food redistributed by both charitable organisations (such as FareShare, Food Cycle) and commercial ones (such as Company Shop, who also operate Community Shop).\n\nPlease review your redistribution figure and ensure you have followed the guidance above correctly."));
        checks.Add(new CheckNotMatch(37, "Bio-redistribution Notes",
            current.GetValue<string>(DataFieldName.BioRedistributionNotes),
            previous?.GetValue<string>(DataFieldName.BioRedistributionNotes),
            ["coffee grounds", "spent grain", "cooking oil", "oil", "biofuel", "biodiesel", "fuel pellets", "fuel logs"],
            "Row 61: The tonnage of food surplus sent to biomaterials may be miscategorised. \n\nMaterials such as coffee grounds, spent grain, cooking oil etc, or other similar materials sent for processing into biofuels (e.g biodiesel or fuel logs/pellets) should be reported in Food Waste destinations under \"Other\" Row 46.\n\nPlease review your entry and amend if required."));

        // ## Targets and Actions: Narrative
        checks.Add(new CheckIfGiven(38, "FLW Reduction Target?",
            current.GetValue<string>(DataFieldName.FLWReductionTarget),
            previous?.GetValue<string>(DataFieldName.FLWReductionTarget),
            "Row 75: Incomplete response. You have not indicated whether your company has set a FLW reduction target.\n\nTo be fully compliant with the Roadmap every business needs to set a FW reduction target, ideally within 6-12 months of committing to the Roadmap. Best practice is to set a baseline year, a target year and % reduction target, with the target taking the form of \"50% reduction by 2030 compared with a baseline of 2021\". Please review and confirm.\n\nIf you are not in a position to state your reduction target then please select the response that most closely reflects your organisation's current position."));
        checks.Add(new CheckNotMatch(39, "FLW Reduction Target: Yes?",
            current.GetValue<string>(DataFieldName.FLWReductionTarget),
            previous?.GetValue<string>(DataFieldName.FLWReductionTarget),
            ["No, but we are currently working on this", "No, but we plan to work on this next year", "No"],
            "Rows 75: You have indicated that your company has not set a FLW reduction target.\n\nTo be fully compliant with the Roadmap every business needs to set a FW reduction target, ideally within 6-12 months of committing to the Roadmap. Best practice is to set a baseline year, a target year and % reduction target, with the target taking the form of \"50% reduction by 2030 compared with a baseline of 2021\". Please provide details of the steps being taken to implement a company FLW reduction target in the Notes (Row 75, Column D)."));
        checks.Add(new CheckFLWReductionTarget(40, "FLW Reduction Targets",
            current.GetValue<string>(DataFieldName.FLWReductionTarget),
            previous?.GetValue<string>(DataFieldName.FLWReductionTarget),
            current.GetValue<string>(DataFieldName.FLWReductionTargetForm),
            current.GetValue<string>(DataFieldName.FLWReductionBaselineYear),
            current.GetValue<string>(DataFieldName.FLWReductionTargetYear),
            current.GetValue<string>(DataFieldName.FLWReductionPercentage),
            "Rows 75-79: Incomplete response. You have indicated that you have set a FLW reduction target, but not provided details of this target.\n\nPlease ensure a baseline year, target year and % reduction target has been provided where appropriate."));
        checks.Add(new CheckMatch(41, "FLW Target Achieved?",
            current.GetValue<string>(DataFieldName.FLWReductionTarget),
            previous?.GetValue<string>(DataFieldName.FLWReductionTarget),
            "Yes, but target has been achieved",
            "Row 75: You have indicated that you have set a FLW reduction target, but that this target has been achieved. Please provide details on whether your organisation has considered revising the original target e.g., increasing the % reduction target, or setting an alternative target to focus on other areas of FLW e.g., redistribution or animal feed (include within the Notes, Row 149).",
            false));
        checks.Add(new CheckIfGiven(42, "FLW Target Form?",
            current.GetValue<string>(DataFieldName.FLWReductionTargetForm),
            previous?.GetValue<string>(DataFieldName.FLWReductionTargetForm),
            "Row 76: Drop-down option not selected. Please indicate what form your FLW reduction target takes. If you have not yet set a FLW reduction target, please select the option that best describes your progress against this."));
        checks.Add(new CheckMatch(43, "FLW Target Year-on-Year?",
            current.GetValue<string>(DataFieldName.FLWReductionTargetForm),
            previous?.GetValue<string>(DataFieldName.FLWReductionTargetForm),
            "Year on year target (no fixed baseline/target years)",
            "Row 76: You have indicated that a year-on-year FLW reduction target has been set. Please provide an explanation on whether your organisation has considered implementing a FLW reduction target that aligns with SDG 12.3 e.g., 50% reduction by 2030 vs set baseline year, and what barriers there are to adopting this form of target (include within the Notes, Row 149).",
            false));
        checks.Add(new CheckIfGiven(44, "FLW Progress",
            current.GetValue<string>(DataFieldName.FLWReductionProgress),
            previous?.GetValue<string>(DataFieldName.FLWReductionProgress),
            "Row 80: Incomplete response. Please provide a description of the progress made this year in reducing your food waste. This may be quantitative e.g., 10% reduction achieved, or a more qualitative description."));
        checks.Add(new CheckFLWReductionEfforts(45, "FLW Reduction Efforts",
            current.GetValues<string>([81, 82, 83, 84], [3]),
            current.GetValues<string>([81, 82, 83, 84], [4]),
            previous?.GetValues<string>([81, 82, 83, 84], [3]),
            previous?.GetValues<string>([81, 82, 83, 84], [4]),
            "Rows 81-84: One or multiple incomplete responses. Please complete all drop down boxes and provide a supporting description, where appropriate (e.g. where action is being taken)."));

        // ## Quantification Methods & Uncertainty
        checks.Add(new CheckIfAllGiven(46, "Method & Frequency",
            current.GetValues<string>([94, 95], [3]),
            previous?.GetValues<string>([94, 95], [3]),
            "Rows 94-95: Drop down not selected for one or multiple options. WRAP is working to better understand the methods used by businesses to measure their food waste data and the frequency these data are updated. Please select an option from the drop down menu(s).",
            2,
            [
                "Estimates based on assumptions or proxy data (e.g. visual estimates, waste factors)",
                "Calculations based on existing business data (e.g. purchases, sales, production data)",
                "Direct measurement of food waste (e.g. weighing or volume)",
                "Automated or technology-enabled measurement (e.g. systems that automatically track waste)",
                "Annually", "Quarterly", "Monthly", "Weekly", "Daily", "Hourly", "Continuously / in real time"
                ]));
        checks.Add(new CheckSiteExclusions(47, "Site Exclusions",
            current.GetValue<int>(DataFieldName.SitesCovered),
            current.GetValue<int>(DataFieldName.SitesTotal),
            current.GetValue<string>(DataFieldName.SitesExclusionNotes),
            previous?.GetValue<string>(DataFieldName.SitesExclusionNotes),
            "Row 97: Incomplete response. You have indicated that some sites have been excluded from the report but have not indicated which sites have been excluded. Please provide details of which sites have been excluded from this report.",
            "[Text] - please list any exclusions from the inventory"));
        checks.Add(new CheckSiteExclusions(48, "Site Exclusion Reason",
            current.GetValue<int>(DataFieldName.SitesCovered),
            current.GetValue<int>(DataFieldName.SitesTotal),
            current.GetValue<string>(DataFieldName.SitesExclusionReasons),
            previous?.GetValue<string>(DataFieldName.SitesExclusionReasons),
            "Row 98: Incomplete response. You have indicated that some sites have been excluded from the report but have not indicated the reasons for these exclusions. Please provide details of why some sites or parts of your operations have been excluded from this report.",
            "[Text] - please give reasons for any exclusions from the inventory"));

        // ## Assurance & Declaration
        checks.Add(new CheckIfGiven(49, "Based on Principles?",
            current.GetValue<string>(DataFieldName.ReportingPrinciples),
            previous?.GetValue<string>(DataFieldName.ReportingPrinciples),
            "Row 106: Drop down menu not selected. The FLWS Principles are stated on the named tab of the Data Capture Sheet. Please review and update response."));
        checks.Add(new CheckMatch(50, "Principles: No/Unsure?",
            current.GetValue<string>(DataFieldName.ReportingPrinciples),
            previous?.GetValue<string>(DataFieldName.ReportingPrinciples),
            ["No", "Unsure"],
            "Row 106: \"No\" or \"Unsure\" selected from the drop down menu when asked if the report is based on the FLW Standard principles. The FLWS Principles of Relevance, Completeness, Consistency, Transparency and Accuracy are stated and defined on the named tab of the Data Capture Sheet.\n\nCan you please review your initial response and clarify if still unsure?",
            false));

        // ## Data Sharing with Retailers
        checks.Add(new CheckDataSharing(51, "Data Sharing",
            current.GetValues<string>([122, 123, 124, 125, 126, 127, 128, 129, 130, 131, 132], [3]),
            current.GetValue<string>(DataFieldName.DataSharingApproval),
            previous?.GetValue<string>(DataFieldName.DataSharingApproval),
            "Yes I give permission for the data to be shared",
            "Yes, the appropriate permission has been sought and granted",
            "Row 136: Incomplete. You have indicated that you give permission to be shared to selected retailers, but not have not provided the suitable data sharing permissions. Please select from the Dropdown menu."));

        // ## Data Reporting
        checks.Add(new CheckMatch(52, "Data Reporting",
            current.GetValue<string>(DataFieldName.DataReporting),
            previous?.GetValue<string>(DataFieldName.DataReporting),
            ["Yes", "No, but this is something we might consider", "No"],
            "Row 144: Incomplete. Please select from the Dropdown menu"));

        return checks;
    }
}
