using System;

namespace DAVE.Models;

public class CheckFLWReductionTarget : CheckBase
{
    private readonly string _target;
    private readonly string _targetForm;
    private readonly string _baselineYear;
    private readonly string _targetYear;
    private readonly string _percentage;

    public override bool Pass
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(_target) && _target.StartsWith("Yes", StringComparison.InvariantCultureIgnoreCase))
            {
                // target set
                // is it year-on-year?  if so, we need both the baseline and target year
                if (!string.IsNullOrWhiteSpace(_targetForm) && _targetForm.StartsWith("Year", StringComparison.InvariantCultureIgnoreCase))
                    return (!string.IsNullOrWhiteSpace(_baselineYear)
                            && _baselineYear.Length == 4
                            && !string.IsNullOrWhiteSpace(_targetYear)
                            && _targetYear.Length == 4);

                // not year-on-year: we need all values
                return !string.IsNullOrWhiteSpace(_target)
                       && (!string.IsNullOrWhiteSpace(_baselineYear) && int.TryParse(_baselineYear, out _) && _baselineYear.Length == 4)
                       && (!string.IsNullOrWhiteSpace(_targetYear) && int.TryParse(_targetYear, out _) && _targetYear.Length == 4)
                       && !string.IsNullOrWhiteSpace(_percentage);
            }

            // if the response isn't "Yes" then this check passes..
            return true;
        }
    }

    public CheckFLWReductionTarget(int number, string name, string current, string? previous, string targetForm, string baselineYear, string targetYear, string percentage, string queryMessage)
        : base(number, name, current, previous, queryMessage)
    {
        _target = current;
        _targetForm = targetForm;
        _baselineYear = baselineYear;
        _targetYear = targetYear;
        _percentage = percentage;
    }
}
