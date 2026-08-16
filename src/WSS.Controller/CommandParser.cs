using System.Text;

namespace WSS.Controller;

/// <summary>
/// Splits a raw command line into a command name and its arguments. Double-quoted regions
/// (e.g. `name="Egyptian Cotton Duvet"`) are treated as a single token with the quotes
/// stripped, so a value can contain spaces.
/// </summary>
public static class CommandParser
{
    public static (string Name, string[] Args) Parse(string input)
    {
        var tokens = Tokenize(input);
        if (tokens.Count == 0)
            return (string.Empty, Array.Empty<string>());

        return (tokens[0].ToUpperInvariant(), tokens.Skip(1).ToArray());
    }

    private static List<string> Tokenize(string input)
    {
        var tokens = new List<string>();
        var current = new StringBuilder();
        var inQuotes = false;
        var hasToken = false;

        foreach (var c in input.Trim())
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                hasToken = true;
                continue;
            }

            if (char.IsWhiteSpace(c) && !inQuotes)
            {
                if (hasToken)
                {
                    tokens.Add(current.ToString());
                    current.Clear();
                    hasToken = false;
                }
                continue;
            }

            current.Append(c);
            hasToken = true;
        }

        if (hasToken)
            tokens.Add(current.ToString());

        return tokens;
    }
}
