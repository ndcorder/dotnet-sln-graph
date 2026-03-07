using System.Text.RegularExpressions;

namespace SlnGraph.Filters;

public static class GlobFilter
{
    public static bool Matches(string input, string pattern)
    {
        if (string.IsNullOrEmpty(pattern))
            return true;

        var regexPattern = GlobToRegex(pattern);
        return Regex.IsMatch(input, regexPattern, RegexOptions.IgnoreCase);
    }

    private static string GlobToRegex(string glob)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append('^');

        var i = 0;
        while (i < glob.Length)
        {
            var c = glob[i];

            if (c == '*')
            {
                if (i + 1 < glob.Length && glob[i + 1] == '*')
                {
                    // ** matches everything including path separators
                    sb.Append(".*");
                    i += 2;
                    // Skip a following / if present
                    if (i < glob.Length && (glob[i] == '/' || glob[i] == '\\'))
                    {
                        i++;
                    }
                    continue;
                }
                else
                {
                    // * matches everything except path separators
                    sb.Append("[^/\\\\]*");
                }
            }
            else if (c == '?')
            {
                sb.Append("[^/\\\\]");
            }
            else if (c == '.')
            {
                sb.Append("\\.");
            }
            else if (c == '(' || c == ')' || c == '{' || c == '}' ||
                     c == '[' || c == ']' || c == '+' || c == '^' ||
                     c == '$' || c == '|')
            {
                sb.Append('\\');
                sb.Append(c);
            }
            else
            {
                sb.Append(c);
            }

            i++;
        }

        sb.Append('$');
        return sb.ToString();
    }
}
