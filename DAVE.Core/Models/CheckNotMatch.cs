using System;
using System.Linq;

namespace DAVE.Models;

public class CheckNotMatch : CheckBase
{
    private readonly bool _pass;

    public override bool Pass => _pass;

    public CheckNotMatch(int number, string name, string current, string? previous, string match, string queryMessage) :
        base(number, name, current, previous, queryMessage)
    {
        _pass = !string.Equals(current, match, StringComparison.InvariantCultureIgnoreCase);
    }

    public CheckNotMatch(int number, string name, string? current, string? previous, string[] matches,
        string queryMessage)
        : base(number, name, current ?? string.Empty, previous, queryMessage)
    {
        // An empty cell has nothing to flag: a missing answer is queried by its own check
        _pass = string.IsNullOrWhiteSpace(current)
                || !matches.Any(m => current.Contains(m, StringComparison.InvariantCultureIgnoreCase));
    }
}
