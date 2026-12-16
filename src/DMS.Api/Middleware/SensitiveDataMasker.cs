using System.Text.RegularExpressions;

namespace DMS.Api.Middleware;

public static class SensitiveDataMasker
{
    private static readonly Regex PasswordRegex = new(
        @"""(password|currentPassword|newPassword|confirmPassword|passwordHash|secret|refreshToken|clientSecret)""\s*:\s*""([^""]+)""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex CardRegex = new(
        @"""(cardNumber|pan|card_number|cardNo)""\s*:\s*""([0-9\s-]{12,19})""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex CvvRegex = new(
        @"""(cvv|cvc|securityCode|cvv2)""\s*:\s*""([0-9]{3,4})""",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static string Mask(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        var result = PasswordRegex.Replace(input, @"""$1"": ""***REDACTED***""");
        result = CvvRegex.Replace(result, @"""$1"": ""***""");
        result = CardRegex.Replace(result, m =>
        {
            var raw = m.Groups[2].Value.Replace(" ", "").Replace("-", "");
            var masked = raw.Length >= 4 ? "**** **** **** " + raw.Substring(raw.Length - 4) : "****";
            return $"\"{m.Groups[1].Value}\": \"{masked}\"";
        });

        return result;
    }
}
