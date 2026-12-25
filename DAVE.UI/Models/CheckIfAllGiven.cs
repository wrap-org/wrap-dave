using System;
using System.Collections.Generic;
using System.Linq;

namespace DAVE.Models;

public class CheckIfAllGiven : CheckBase
{
    private readonly IEnumerable<string> _currentValues;
    private readonly int _requiredCurrentValueCount;
    private readonly string[] _allowedValues;

    public override bool Pass => _currentValues.Count() == _requiredCurrentValueCount
                                 && _currentValues.All(v => IsAllowed(v, _allowedValues));

    public CheckIfAllGiven(int number,
        string name,
        IEnumerable<string> current,
        IEnumerable<string>? previous,
        string queryResult,
        int requiredCurrentValueCount,
        string[] allowedValues)
        : base(number,
            name,
            string.Empty,
            string.Empty,
            queryResult)
    {
        _currentValues = current;
        _requiredCurrentValueCount = requiredCurrentValueCount;
        _allowedValues = allowedValues;

        var allowedValuesString = string.Join("/", _allowedValues);

        Current = Pass
            ? $"All {allowedValuesString}"
            : $"{CountValuesMissing(current, allowedValues)} missing";

        if (previous != null)
            Previous = previous.Count() == CountValuesMissing(previous, allowedValues)
                ? $"All {allowedValuesString}"
                : $"{CountValuesMissing(previous, allowedValues)} missing";
    }

    private static int CountValuesMissing(IEnumerable<string> values, string[] allowedValues)
    {
        return values
            .Count(v => !IsAllowed(v, allowedValues));
    }

    // Some template drop-down options carry trailing spaces (e.g. "Weekly " in MultiChoiceAnswers!A151)
    private static bool IsAllowed(string? value, string[] allowedValues)
    {
        return allowedValues.Contains((value ?? string.Empty).Trim(), StringComparer.InvariantCultureIgnoreCase);
    }
}
