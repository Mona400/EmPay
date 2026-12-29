using System.Text.RegularExpressions;

namespace EmPay.Payroll.Domain;

public readonly record struct PayrollPeriod(int Year, int Month)
{
    private static readonly Regex Format = new(@"^(\d{4})-(0[1-9]|1[0-2])$", RegexOptions.Compiled);

    /// <summary>Months since year 0. Lets periods be compared with plain integers.</summary>
    public int Index => Year * 12 + Month;

    public static PayrollPeriod FromDate(DateOnly date) => new(date.Year, date.Month);

    public static bool TryParse(string? text, out PayrollPeriod period)
    {
        var match = text is null ? null : Format.Match(text);
        if (match is null || !match.Success)
        {
            period = default;
            return false;
        }

        period = new PayrollPeriod(int.Parse(match.Groups[1].Value), int.Parse(match.Groups[2].Value));
        return true;
    }

    public override string ToString() => $"{Year:D4}-{Month:D2}";
}
