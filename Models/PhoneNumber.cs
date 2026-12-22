using System.Text.RegularExpressions;

namespace TeamsBlockManager.Models;

public static class PhoneNumber
{
    // Returns the number as "+" and digits, or null if it is not valid.
    // UK numbers starting with 0 become +44. The result is used in a
    // tenant-wide block pattern, so nothing but digits may follow the "+".
    // normaliseNumber in App.jsx previews this rule: keep them in step.
    public static string? Normalise(string? input)
    {
        // "+44 (0)1234..." includes a trunk zero that is never dialled
        // internationally, so removing only the brackets would be wrong.
        if (input is null || input.Contains("(0)"))
        {
            return null;
        }

        string number =
            Regex.Replace(input, @"[\s\-.()]", "");

        if (number.StartsWith("00"))
        {
            number = "+" + number[2..];
        }
        else if (Regex.IsMatch(number, @"^0[1-9][0-9]{8,9}\z"))
        {
            number = "+44" + number[1..];
        }

        return Regex.IsMatch(number, @"^\+[1-9][0-9]{4,14}\z")
            ? number
            : null;
    }

    // The number an entry's name says it is for, or null if the name is
    // not a phone number.
    public static string? FromIdentity(string? identity)
    {
        var match =
            Regex.Match(
                identity ?? "",
                @"^(?:Blocked-)?\+?([0-9]{7,16})\z",
                RegexOptions.IgnoreCase);

        if (!match.Success)
        {
            return null;
        }

        string digits = match.Groups[1].Value;

        return Normalise(
            digits.StartsWith('0')
                ? digits
                : "+" + digits);
    }
}
