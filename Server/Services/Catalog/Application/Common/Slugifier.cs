using System.Text;
using System.Text.RegularExpressions;

namespace Application.Common;

public static class Slugifier
{
    private static readonly Dictionary<char, string> Map = new()
    {
        ['а']="a",['б']="b",['в']="v",['г']="h",['ґ']="g",['д']="d",['е']="e",['є']="ie",['ж']="zh",['з']="z",
        ['и']="y",['і']="i",['ї']="i",['й']="i",['к']="k",['л']="l",['м']="m",['н']="n",['о']="o",['п']="p",
        ['р']="r",['с']="s",['т']="t",['у']="u",['ф']="f",['х']="kh",['ц']="ts",['ч']="ch",['ш']="sh",
        ['щ']="shch",['ь']="",['ю']="iu",['я']="ia",['ы']="y",['э']="e",['ъ']="",['ё']="e"
    };

    public static string Slugify(string input)
    {
        var sb = new StringBuilder();
        foreach (var ch in input.Trim().ToLowerInvariant())
        {
            if (Map.TryGetValue(ch, out var tr)) sb.Append(tr);
            else if (char.IsAsciiLetterOrDigit(ch)) sb.Append(ch);
            else sb.Append('-');
        }

        var slug = Regex.Replace(sb.ToString(), "-{2,}", "-").Trim('-');
        if (slug.Length > 80) slug = slug[..80].TrimEnd('-');
        return slug.Length == 0 ? "item" : slug;
    }
}
