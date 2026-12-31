using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds an allowance or a charge of a reported document or of a line.</summary>
public sealed class TddAllowanceChargeBuilder : TddPartBuilder<AllowanceChargeType>
{
    /// <summary>Makes a builder of a profile, for the amounts in the currency of the document.</summary>
    public TddAllowanceChargeBuilder(TddPartProfile profile, string? documentCurrencyCode)
        : base(profile)
    {
        DocumentCurrencyCode = documentCurrencyCode;
    }

    /// <summary>The currency of the amounts.</summary>
    public string? DocumentCurrencyCode { get; }

    /// <summary>Whether it is a charge (<c>true</c>) or an allowance (<c>false</c>, the default).</summary>
    public bool IsCharge { get; set; }

    /// <summary>The reason code; optional.</summary>
    public string? ReasonCode { get; set; }

    /// <summary>The reason; optional.</summary>
    public string? Reason { get; set; }

    /// <summary>The percentage (multiplier factor); optional.</summary>
    public decimal? MultiplicationFactor { get; set; }

    /// <summary>The amount.</summary>
    public decimal? Amount { get; set; }

    /// <summary>The base amount; optional.</summary>
    public decimal? BaseAmount { get; set; }

    /// <summary>The tax category; optional.</summary>
    public TaxCategoryType? TaxCategory { get; set; }

    /// <summary>Builds the tax category by a <see cref="TddTaxCategoryBuilder"/> of this builder's log (<c>null</c> when incomplete).</summary>
    public TddAllowanceChargeBuilder WithTaxCategory(Action<TddTaxCategoryBuilder> configure)
    {
        TaxCategory = BuildPart<TddTaxCategoryBuilder, TaxCategoryType>(new(Profile), configure, nameof(TaxCategory));
        return this;
    }

    /// <summary>Takes the fields of a UBL allowance or charge (its first tax category, unless <paramref name="withTaxCategory"/> is <c>false</c>).</summary>
    public TddAllowanceChargeBuilder InitFromUbl(AllowanceChargeType allowanceCharge, bool withTaxCategory = true)
    {
        ArgumentNullException.ThrowIfNull(allowanceCharge);
        if (allowanceCharge.ChargeIndicator is { } indicator)
        {
            IsCharge = indicator.Value;
        }

        ReasonCode = allowanceCharge.AllowanceChargeReasonCode?.Value;
        if (allowanceCharge.AllowanceChargeReason.Count > 0)
        {
            Reason = allowanceCharge.AllowanceChargeReason[0].Value;
        }

        MultiplicationFactor = allowanceCharge.MultiplierFactorNumeric?.Value;
        Amount = allowanceCharge.Amount?.Value;
        BaseAmount = allowanceCharge.BaseAmount?.Value;
        if (withTaxCategory && allowanceCharge.TaxCategory.Count > 0)
        {
            var category = allowanceCharge.TaxCategory[0];
            WithTaxCategory(c =>
            {
                c.InitFromUbl(category);
                if (!Profile.TaxExemptionOfItemsAndAllowances)
                {
                    c.TaxExemptionReason = null;
                    c.TaxExemptionReasonCode = null;
                }
            });
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log) => TddBuilderChecks.Required(log, Profile.ErrorPrefix("AllowanceCharge"), "Amount", Amount);

    /// <inheritdoc/>
    protected override AllowanceChargeType Create()
    {
        var result = new AllowanceChargeType
        {
            ChargeIndicator = new ChargeIndicatorType(IsCharge),
            Amount = new AmountType(Amount!.Value) { CurrencyID = DocumentCurrencyCode },
        };
        if (!string.IsNullOrEmpty(ReasonCode))
        {
            result.AllowanceChargeReasonCode = new AllowanceChargeReasonCodeType(ReasonCode);
        }

        if (!string.IsNullOrEmpty(Reason))
        {
            result.AllowanceChargeReason.Add(new AllowanceChargeReasonType(Reason));
        }

        if (MultiplicationFactor is { } factor)
        {
            result.MultiplierFactorNumeric = new MultiplierFactorNumericType(factor);
        }

        if (BaseAmount is { } baseAmount)
        {
            result.BaseAmount = new BaseAmountType(baseAmount) { CurrencyID = DocumentCurrencyCode };
        }

        if (TaxCategory is not null)
        {
            result.TaxCategory.Add(TaxCategory);
        }

        return result;
    }
}
