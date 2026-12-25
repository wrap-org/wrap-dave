using System;

namespace DAVE.Models;

public class CheckDateRangeContinuous : CheckDateRange
{
    private readonly DateTime? _previousStart;
    private readonly DateTime? _previousEnd;

    public override bool Pass
    {
        get
        {
            // nothing to compare against: pass
            if (!_previousStart.HasValue || !_previousEnd.HasValue)
                return true;

            // a start or end that is blank or not a date: fail
            if (!_start.HasValue || !_end.HasValue)
                return false;

            // continuousness and overlap check
            var diff = _start.Value - _previousEnd.Value;
            if (Math.Abs(diff.TotalDays) > _daysAllowed)
                return false;

            return true;
        }
    }

    public CheckDateRangeContinuous(int number,
        string name,
        DateValue start,
        DateValue end,
        DateValue? previousStart,
        DateValue? previousEnd,
        int daysAllowed,
        string queryMessage)
        : base(number, name, start, end, daysAllowed, queryMessage)
    {
        _previousStart = previousStart?.Date;
        _previousEnd = previousEnd?.Date;

        Previous = previousStart.HasValue
            ? $"{previousStart}-{previousEnd}"
            : string.Empty;
    }

}
