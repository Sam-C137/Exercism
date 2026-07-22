public static class Identifier
{
    public static string Clean(string identifier)
    {
        return new string(
            ToCamel(identifier.Replace(" ", "_")
                .Replace("\0", "CTRL"))
                .Where(c => char.IsLetter(c) || c == '_')
                .Where(c => !char.IsLower(c) || c < 0x03B1 || c > 0x03C9)
                .ToArray());
    }

    private static string ToCamel(string seq)
    {
        if (!seq.Contains('-')) return seq;
        var parts = seq.Split('-');
        for (var i = 1; i < parts.Length; i++)
        {
            parts[i] = char.ToUpper(parts[i][0]) + parts[i][1..];
        }
        return string.Join("", parts);
    }
}
