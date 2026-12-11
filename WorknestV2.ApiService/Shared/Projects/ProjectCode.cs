namespace WorknestV2.ApiService.Shared.Projects;

using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Rules for project codes (the prefix of ticket identifiers such as "ECOM-12"):
/// 2 to 10 characters, upper-case letters and digits, starting with a letter.
/// </summary>
public static partial class ProjectCode
{
    /// <summary>
    /// Minimum length of a project code.
    /// </summary>
    public const int MinLength = 2;

    /// <summary>
    /// Maximum length of a project code.
    /// </summary>
    public const int MaxLength = 10;

    /// <summary>
    /// Message shown when a code does not meet the format rules.
    /// </summary>
    public const string FormatError =
        "Project code must be 2-10 characters, letters and digits only, and start with a letter";

    [GeneratedRegex("^[A-Z][A-Z0-9]{1,9}$")]
    private static partial Regex CodePattern();

    /// <summary>
    /// Trims and upper-cases a code. Returns an empty string for null or blank input.
    /// </summary>
    public static string Normalize(string? code) =>
        (code ?? "").Trim().ToUpperInvariant();

    /// <summary>
    /// True when the (already normalized) code meets the format rules.
    /// </summary>
    public static bool IsValid(string code) => CodePattern().IsMatch(code);

    /// <summary>
    /// Builds a code from a project name: the initials of a multi-word name
    /// ("Analytics Dashboard" → "AD") or the start of a single-word name ("Worknest" → "WORK").
    /// Always returns a valid code.
    /// </summary>
    public static string FromName(string? name)
    {
        var words = Regex.Split(name ?? "", "[^A-Za-z0-9]+")
            .Where(w => w.Length > 0)
            .ToArray();

        string candidate;
        if (words.Length >= 2)
        {
            var initials = new StringBuilder();
            foreach (var word in words)
                initials.Append(word[0]);
            candidate = initials.ToString();
        }
        else
        {
            candidate = words.Length == 1 ? words[0] : "";
            if (candidate.Length > 4)
                candidate = candidate[..4];
        }

        candidate = Normalize(candidate);
        if (candidate.Length == 0 || !char.IsLetter(candidate[0]))
            candidate = "P" + candidate;
        if (candidate.Length < MinLength)
            candidate = candidate.PadRight(MinLength, 'X');
        if (candidate.Length > MaxLength)
            candidate = candidate[..MaxLength];

        return candidate;
    }

    /// <summary>
    /// Returns <paramref name="baseCode"/>, or the first "{baseCode}{n}" variant not in
    /// <paramref name="takenCodes"/>, trimmed so it stays within <see cref="MaxLength"/>.
    /// </summary>
    public static string MakeUnique(string baseCode, ICollection<string> takenCodes)
    {
        if (!takenCodes.Contains(baseCode))
            return baseCode;

        for (var n = 2; ; n++)
        {
            var suffix = n.ToString();
            var stem = baseCode.Length + suffix.Length > MaxLength
                ? baseCode[..(MaxLength - suffix.Length)]
                : baseCode;
            var candidate = stem + suffix;
            if (!takenCodes.Contains(candidate))
                return candidate;
        }
    }
}
