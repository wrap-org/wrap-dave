using System;

namespace DAVE.Models;

public class CheckDateRange : CheckBase
{
    protected readonly DateTime? _start;
    protected readonly DateTime? _end;
    protected readonly int _daysAllowed;

    public override bool Pass
    {
        get
        {
            // a start or end that is blank or not a date: fail
            if (!_start.HasValue || !_end.HasValue)
                return false;

            var diff = _end.Value - _start.Value;
            var driftFromAFullYear = Math.Abs(364 - diff.TotalDays);
            return driftFromAFullYear <= _daysAllowed;
        }
    }

    public CheckDateRange(int number, string name, DateValue start, DateValue end, int daysAllowed, string queryMessage) : base(number, name, $"{start}-{end}", string.Empty, queryMessage)
    {
        _start = start.Date;
        _end = end.Date;
        _daysAllowed = daysAllowed;
    }
}
