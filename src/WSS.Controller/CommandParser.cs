namespace WSS.Controller;

/// <summary>Splits a raw command line into a command name and its arguments.</summary>
public static class CommandParser
{
    public static (string Name, string[] Args) Parse(string input)
    {
        var tokens = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length == 0)
            return (string.Empty, Array.Empty<string>());

        return (tokens[0].ToUpperInvariant(), tokens.Skip(1).ToArray());
    }
}
