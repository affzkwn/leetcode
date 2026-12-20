
using System;
using System.Text;
public static class Identifier
{
    public static string Clean(string identifier)
    {
            if (identifier is null)
        return string.Empty;

    identifier = ReplaceUnderscores(identifier);
    identifier = ReplaceCTRLCharacter(identifier);
    identifier = ConvertKebabToCamel(identifier);
    identifier = OmitNotLetters(identifier);
    identifier = OmitGreekLetters(identifier);

    return identifier;
    }

    private static string ReplaceUnderscores(string id)
    {
        string cleaned = id.Replace(" ","_");
        return cleaned;
    }
    private static string ReplaceCTRLCharacter(string id)
    {
        string cleaned = id.Replace("\0","CTRL");
        return cleaned;
    }
    private static string ConvertKebabToCamel(string id)
    {
       if (string.IsNullOrEmpty(id) || !id.Contains('-'))
            return id;

        var parts = id.Split('-');
        var result = new StringBuilder(parts[0]); // first word unchanged

        for (var i = 1; i < parts.Length; i++)
        {
            if (string.IsNullOrEmpty(parts[i]))
                continue;

            // Capitalize first letter of the word
            var firstChar = char.ToUpper(parts[i][0]);
            var rest = parts[i].Substring(1);

            result.Append(firstChar).Append(rest);
        }

        return result.ToString();
    }
    private static string OmitNotLetters(string id)
    {
        if (string.IsNullOrEmpty(id))
        return string.Empty;

    var result = new StringBuilder();

    foreach (char c in id)
    {
        if (c == '_' || char.IsLetter(c))
            result.Append(c);
    }

    return result.ToString();
    }
    private static string OmitGreekLetters(string id)
    {
        if (string.IsNullOrEmpty(id))
            return string.Empty;

        var sb = new StringBuilder();

        foreach (char c in id)
        {
            // Skip lowercase Greek letters α to ω
            if (c >= 'α' && c <= 'ω')
                continue;

            sb.Append(c);
        }

        return sb.ToString();
    }
}
