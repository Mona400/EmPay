namespace EmPay.Payroll.Domain;

/// <summary>Raw configuration, bound from the "Payroll" section of appsettings.json.</summary>
public sealed class PayrollOptions
{
    public List<TaxBracketOptions> TaxBrackets { get; set; } = [];

    public SocialInsuranceOptions SocialInsurance { get; set; } = new();
}

public sealed class TaxBracketOptions
{
    /// <summary>Upper limit of the bracket. Null means no limit (only allowed on the last bracket).</summary>
    public decimal? Upper { get; set; }

    public decimal Rate { get; set; }
}

public sealed class SocialInsuranceOptions
{
    public decimal Rate { get; set; }

    public decimal? MonthlyCap { get; set; }
}
