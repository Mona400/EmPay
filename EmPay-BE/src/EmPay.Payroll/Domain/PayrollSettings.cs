namespace EmPay.Payroll.Domain;

public sealed record TaxBracket(decimal Lower, decimal? Upper, decimal Rate);

/// <summary>Validated payroll rules. Built once at startup from <see cref="PayrollOptions"/>.</summary>
public sealed class PayrollSettings
{
    private PayrollSettings(IReadOnlyList<TaxBracket> taxBrackets, decimal socialInsuranceRate, decimal? socialInsuranceCap)
    {
        TaxBrackets = taxBrackets;
        SocialInsuranceRate = socialInsuranceRate;
        SocialInsuranceMonthlyCap = socialInsuranceCap;
    }

    public IReadOnlyList<TaxBracket> TaxBrackets { get; }

    public decimal SocialInsuranceRate { get; }

    public decimal? SocialInsuranceMonthlyCap { get; }

    public static PayrollSettings From(PayrollOptions options)
    {
        if (options.TaxBrackets.Count == 0)
            throw new InvalidOperationException("Payroll:TaxBrackets must contain at least one bracket.");

        var brackets = new List<TaxBracket>();
        decimal lower = 0;

        for (var index = 0; index < options.TaxBrackets.Count; index++)
        {
            var bracket = options.TaxBrackets[index];
            var isLast = index == options.TaxBrackets.Count - 1;

            if (bracket.Rate < 0 || bracket.Rate > 1)
                throw new InvalidOperationException("Tax bracket rates must be between 0 and 1.");

            if (bracket.Upper is null && !isLast)
                throw new InvalidOperationException("Only the last tax bracket can have no upper limit.");

            if (bracket.Upper is not null && bracket.Upper <= lower)
                throw new InvalidOperationException("Tax bracket upper limits must increase from one bracket to the next.");

            brackets.Add(new TaxBracket(lower, bracket.Upper, bracket.Rate));
            lower = bracket.Upper ?? lower;
        }

        var insurance = options.SocialInsurance;
        if (insurance.Rate < 0 || insurance.Rate > 1)
            throw new InvalidOperationException("Social insurance rate must be between 0 and 1.");

        if (insurance.MonthlyCap is < 0)
            throw new InvalidOperationException("Social insurance monthly cap cannot be negative.");

        return new PayrollSettings(brackets, insurance.Rate, insurance.MonthlyCap);
    }
}
