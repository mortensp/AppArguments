using System.Collections.Generic;
using System.Linq;

namespace AppArguments;

public static class ArgumentsExtensions
{
    public static string ToFormattedString(this Dictionary<string, string> values)
    {
        if (values == null || values.Count == 0)
            return string.Empty;

        return string.Join(", ", values.Select(kv => kv.Key + ":" + kv.Value));
    }

    public static U Lookup<T, U>(this Dictionary<T, U> dict, T key, U defaultValue)
    {
        if (dict.TryGetValue(key, out U value))
            return value;
        else
            return defaultValue;
    }

    public static U Lookup<T, U>(this Dictionary<T, U> dict, T key)
    {
        if (dict.TryGetValue(key, out U value))
            return value;
        else
            return default;
    }
}
