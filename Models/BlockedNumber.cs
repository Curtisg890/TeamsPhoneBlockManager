using System.Text.RegularExpressions;

namespace TeamsBlockManager.Models;

public class BlockedNumber
{
    public string? Identity { get; set; }

    public string? Description { get; set; }

    public string? Pattern { get; set; }

    public bool Enabled { get; set; }

    // Set when the entry's name is a phone number its pattern misses.
    public string? Problem
    {
        get
        {
            string? number =
                PhoneNumber.FromIdentity(Identity);

            return number is null || Matches(number)
                ? null
                : $"Does not block {number}";
        }
    }

    public bool Matches(string number)
    {
        try
        {
            return Regex.IsMatch(
                number,
                Pattern ?? @"\z\A.",
                RegexOptions.None,
                TimeSpan.FromMilliseconds(100));
        }
        catch (Exception ex)
            when (ex is ArgumentException
                or RegexMatchTimeoutException)
        {
            return false;
        }
    }
}