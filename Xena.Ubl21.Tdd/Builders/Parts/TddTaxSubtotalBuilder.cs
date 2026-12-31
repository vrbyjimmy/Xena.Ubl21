using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds a tax subtotal: the taxable amount, the tax amount (in the currency of its tax total) and the tax category.</summary>
public sealed class TddTaxSubtotalBuilder : TddPartBuilder<TaxSubtotalType>
{
    /// <summary>Makes a builder of a profile, for the amounts in a currency.</summary>
    public TddTaxSubtotalBuilder(TddPartProfile profile, string currencyCode)
        : base(profile)
    {
        ArgumentException.ThrowIfNullOrEmpty(currencyCode);
        CurrencyCode = currencyCode;
    }

    /// <summary>The currency of the amounts.</summary>
    public string CurrencyCode { get; }

    /// <summary>The taxable amount.</summary>
    public decimal? TaxableAmount { get; set; }

    /// <summary>The tax amount.</summary>
    public decimal? TaxAmount { get; set; }

    /// <summary>The tax category.</summary>
    public TaxCategoryType? TaxCategory { get; set; }

    /// <summary>Builds the tax category by a <see cref="TddTaxCategoryBuilder"/> of this builder's log (<c>null</c> when incomplete).</summary>
    public TddTaxSubtotalBuilder WithTaxCategory(Action<TddTaxCategoryBuilder> configure)
    {
        TaxCategory = BuildPart<TddTaxCategoryBuilder, TaxCategoryType>(new(Profile), configure, nameof(TaxCategory));
        return this;
    }

    /// <summary>Takes the fields of a UBL tax subtotal.</summary>
    public TddTaxSubtotalBuilder InitFromUbl(TaxSubtotalType subtotal)
    {
        ArgumentNullException.ThrowIfNull(subtotal);
        TaxableAmount = subtotal.TaxableAmount?.Value;
        TaxAmount = subtotal.TaxAmount?.Value;
        TaxCategory = subtotal.TaxCategory is { } category ? BuildPart<TddTaxCategoryBuilder, TaxCategoryType>(new(Profile), c => c.InitFromUbl(category), nameof(TaxCategory)) : null;
        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var prefix = Profile.ErrorPrefix("TaxSubtotal");
        var ok = TddBuilderChecks.Required(log, prefix, "TaxableAmount", TaxableAmount);
        ok &= TddBuilderChecks.Required(log, prefix, "TaxAmount", TaxAmount);
        ok &= TddBuilderChecks.Required(log, prefix, "TaxCategory", TaxCategory);
        return ok;
    }

    /// <inheritdoc/>
    protected override TaxSubtotalType Create() => new()
    {
        TaxableAmount = new TaxableAmountType(TaxableAmount!.Value) { CurrencyID = CurrencyCode },
        TaxAmount = new TaxAmountType(TaxAmount!.Value) { CurrencyID = CurrencyCode },
        TaxCategory = TaxCategory,
    };
}
