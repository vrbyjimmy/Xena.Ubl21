using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds a tax total of a currency: the tax amount and its subtotals.</summary>
public sealed class TddTaxTotalBuilder : TddPartBuilder<TaxTotalType>
{
    /// <summary>Makes a builder of a profile, for the amounts in a currency.</summary>
    public TddTaxTotalBuilder(TddPartProfile profile, string currencyCode)
        : base(profile)
    {
        ArgumentException.ThrowIfNullOrEmpty(currencyCode);
        CurrencyCode = currencyCode;
    }

    /// <summary>The currency of the amounts.</summary>
    public string CurrencyCode { get; }

    /// <summary>The tax amount.</summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>The subtotals.</summary>
    public List<TaxSubtotalType> Subtotals { get; } = [];

    /// <summary>Adds a subtotal built by a <see cref="TddTaxSubtotalBuilder"/> of this builder's log and currency (left out when incomplete, and then this builder fails).</summary>
    public TddTaxTotalBuilder AddTaxSubtotal(Action<TddTaxSubtotalBuilder> configure)
    {
        if (BuildPart<TddTaxSubtotalBuilder, TaxSubtotalType>(new(Profile, CurrencyCode), configure) is { } subtotal)
        {
            Subtotals.Add(subtotal);
        }

        return this;
    }

    /// <summary>Takes the fields of a UBL tax total, its subtotals included.</summary>
    public TddTaxTotalBuilder InitFromUbl(TaxTotalType taxTotal)
    {
        ArgumentNullException.ThrowIfNull(taxTotal);
        TaxAmount = taxTotal.TaxAmount?.Value;
        foreach (var subtotal in taxTotal.TaxSubtotal)
        {
            AddTaxSubtotal(s => s.InitFromUbl(subtotal));
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log) => TddBuilderChecks.Required(log, Profile.ErrorPrefix("TaxTotal"), "TaxAmount", TaxAmount);

    /// <inheritdoc/>
    protected override TaxTotalType Create() => new()
    {
        TaxAmount = new TaxAmountType(TaxAmount!.Value) { CurrencyID = CurrencyCode },
        TaxSubtotal = [.. Subtotals],
    };
}
