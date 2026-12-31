using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds a tax category: its ID (as <c>S</c>), percentage, tax scheme and exemption reason.</summary>
public sealed class TddTaxCategoryBuilder : TddPartBuilder<TaxCategoryType>
{
    /// <summary>Makes a builder of a profile.</summary>
    public TddTaxCategoryBuilder(TddPartProfile profile)
        : base(profile)
    {
    }

    /// <summary>The ID of the category (as <c>S</c>).</summary>
    public string? Id { get; set; }

    /// <summary>The percentage; optional.</summary>
    public decimal? Percentage { get; set; }

    /// <summary>The ID of the tax scheme (as <c>VAT</c>).</summary>
    public string? TaxSchemeId { get; set; }

    /// <summary>The tax exemption reason; optional.</summary>
    public string? TaxExemptionReason { get; set; }

    /// <summary>The code of the tax exemption reason; optional.</summary>
    public string? TaxExemptionReasonCode { get; set; }

    /// <summary>Sets <see cref="TaxSchemeId"/> to <c>VAT</c>.</summary>
    public TddTaxCategoryBuilder SetTaxSchemeVat()
    {
        TaxSchemeId = "VAT";
        return this;
    }

    /// <summary>Takes the fields of a UBL tax category (the last non-empty exemption reason).</summary>
    public TddTaxCategoryBuilder InitFromUbl(TaxCategoryType category)
    {
        ArgumentNullException.ThrowIfNull(category);
        Id = category.ID?.Value;
        Percentage = category.Percent?.Value;
        if (category.TaxScheme is { } scheme)
        {
            TaxSchemeId = scheme.ID?.Value;
        }

        foreach (var reason in category.TaxExemptionReason)
        {
            if (!string.IsNullOrEmpty(reason.Value))
            {
                TaxExemptionReason = reason.Value;
            }
        }

        if (category.TaxExemptionReasonCode is { } code)
        {
            TaxExemptionReasonCode = code.Value;
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var prefix = Profile.ErrorPrefix("TaxCategory");
        var ok = !Profile.TaxCategoryIdRequired || TddBuilderChecks.Required(log, prefix, "ID", Id);
        ok &= TddBuilderChecks.Required(log, prefix, "TaxSchemeID", TaxSchemeId);
        return ok;
    }

    /// <inheritdoc/>
    protected override TaxCategoryType Create()
    {
        var category = new TaxCategoryType { TaxScheme = new TaxSchemeType { ID = new IDType(TaxSchemeId!) } };
        if (!string.IsNullOrEmpty(Id))
        {
            category.ID = new IDType(Id);
        }

        if (Percentage is { } percentage)
        {
            category.Percent = new PercentType(percentage);
        }

        if (!string.IsNullOrEmpty(TaxExemptionReason))
        {
            category.TaxExemptionReason.Add(new TaxExemptionReasonType(TaxExemptionReason));
        }

        if (!string.IsNullOrEmpty(TaxExemptionReasonCode))
        {
            category.TaxExemptionReasonCode = new TaxExemptionReasonCodeType(TaxExemptionReasonCode);
        }

        return category;
    }
}
