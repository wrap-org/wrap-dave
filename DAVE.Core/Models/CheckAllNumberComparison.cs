using System;
using System.Collections.Generic;
using System.Linq;

namespace DAVE.Models;

public class CheckAllNumberComparison : CheckBase
{
    private const int MinimumNoteLength = 4;

    private readonly IEnumerable<decimal> _current;
    private readonly IEnumerable<decimal>? _previous;
    private readonly IEnumerable<string>? _notes;
    private readonly IEnumerable<string>? _answers;
    private readonly int _percentageDifferenceAllowed;

    private readonly string _comparisonQueryMessage;
    private readonly string _dataMissingQueryMessage;
    private readonly QueryReason _queryReason;

    private enum QueryReason
    {
        None,
        Comparison,
        DataMissing
    }

    private QueryReason Check()
    {
        // nothing provided, unless every row is answered "No" (e.g. a business with no surplus);
        // a "No" section still goes through the comparison, so a drop to zero needs a note
        if (_current.All(x => x == 0) && !AllAnsweredNo())
            return QueryReason.DataMissing;

        if (_previous == null)
            return QueryReason.None;            // nothing to compare against, PASS

        if (_current.Count() != _previous.Count())
            throw new ArgumentException("Arrays of decimals must have the same length.");

        if (_notes != null && _notes.Count() != _current.Count())
            throw new ArgumentException("Notes array must have the same length as the current values array.");

        var percentageDifferenceAllowed = _percentageDifferenceAllowed / 100m;

        for (int i = 0; i < _current.Count(); i++)
        {
            var one = _current.ElementAt(i);
            var two = _previous.ElementAt(i);

            var min = Math.Min(one, two);
            var max = Math.Max(one, two);

            if (min == 0)
            {
                // going from/to zero is an infinite percentage change, unless both are zero or a note explains it
                if (max == 0 || HasExplanationNote(i))
                    continue;

                return QueryReason.Comparison;
            }

            var percentageDifference = (max - min) / min;
            if (percentageDifference >= percentageDifferenceAllowed)
                if (!HasExplanationNote(i))
                    return QueryReason.Comparison;
        }

        return QueryReason.None;    // All values within allowed difference, or are explained with notes
    }

    private bool AllAnsweredNo()
    {
        return _answers != null
               && _answers.Count() == _current.Count()
               && _answers.All(a => string.Equals(a?.Trim(), "No", StringComparison.InvariantCultureIgnoreCase));
    }

    private bool HasExplanationNote(int index)
    {
        return _notes != null
               && !string.IsNullOrWhiteSpace(_notes.ElementAt(index))
               && _notes.ElementAt(index).Trim().Length > MinimumNoteLength;
    }


    public override bool Pass => _queryReason == QueryReason.None;

    public override string QueryMessage
    {
        get
        {
            return _queryReason switch
            {
                QueryReason.None => string.Empty,
                QueryReason.Comparison => _comparisonQueryMessage,
                QueryReason.DataMissing => _dataMissingQueryMessage,
                _ => string.Empty
            };
        }
    }

    public CheckAllNumberComparison(
        int number,
        string name,
        IEnumerable<decimal> current,
        IEnumerable<decimal>? previous,
        int percentageDifferenceAllowed,
        string comparisonQueryMessage,
        string dataMissingQueryMessage)
        : this(number, name, current, previous, null, percentageDifferenceAllowed,comparisonQueryMessage, dataMissingQueryMessage) { }

    public CheckAllNumberComparison(
        int number,
        string name,
        IEnumerable<decimal> current,
        IEnumerable<decimal>? previous,
        IEnumerable<string>? notes,
        int percentageDifferenceAllowed,
        string comparisonQueryMessage,
        string dataMissingQueryMessage)
        : this(number, name, current, previous, notes, null, percentageDifferenceAllowed, comparisonQueryMessage, dataMissingQueryMessage) { }

    /// <param name="answers">Per-row "Do you send ... to this destination?" answers (Yes/No/Unsure)</param>
    public CheckAllNumberComparison(
        int number,
        string name,
        IEnumerable<decimal> current,
        IEnumerable<decimal>? previous,
        IEnumerable<string>? notes,
        IEnumerable<string>? answers,
        int percentageDifferenceAllowed,
        string comparisonQueryMessage,
        string dataMissingQueryMessage)
        : base(number, name, $"{current.Count(x => x > 0)} values given", previous != null ? $"{previous.Count(x => x > 0)} values given" : "No previous sheet given", string.Empty)
    {
        _current = current;
        _previous = previous;
        _notes = notes;
        _answers = answers;
        _percentageDifferenceAllowed = percentageDifferenceAllowed;

        _comparisonQueryMessage = comparisonQueryMessage;
        _dataMissingQueryMessage = dataMissingQueryMessage;

        _queryReason = Check();
    }
}
