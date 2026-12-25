using System;

namespace DAVE.Models;

/// <summary>
/// A date as a submission holds it: the date, when the cell can be read as one, and otherwise what the cell holds
/// </summary>
public readonly record struct DateValue(DateTime? Date, string Text)
{
    public static implicit operator DateValue(DateTime date) => new(date, string.Empty);

    /// <summary>
    /// The date as the results show it, or what the cell holds when that is not a date ("(blank)" when it is empty)
    /// </summary>
    public override string ToString()
    {
        if (Date.HasValue)
            return $"{Date:d}";

        return string.IsNullOrWhiteSpace(Text) ? "(blank)" : Text.Trim();
    }
}
