using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Small UBL parts the builders of the reported documents share.</summary>
public static class TddUblParts
{
    /// <summary>An invoice period of a start, an end and a description code; <c>null</c> if all three are empty.</summary>
    public static PeriodType? Of(DateOnly? start, DateOnly? end, string? descriptionCode)
    {
        if (start is null && end is null && string.IsNullOrEmpty(descriptionCode))
        {
            return null;
        }

        var period = new PeriodType();
        if (start is { } s)
        {
            period.StartDate = new StartDateType(s);
        }

        if (end is { } e)
        {
            period.EndDate = new EndDateType(e);
        }

        if (!string.IsNullOrEmpty(descriptionCode))
        {
            period.DescriptionCode.Add(new DescriptionCodeType(descriptionCode));
        }

        return period;
    }

    /// <summary>A price of an amount in a currency and an optional base quantity (with its unit).</summary>
    public static PriceType Price(decimal amount, string? currencyCode, decimal? baseQuantity, string? baseQuantityUnitCode)
    {
        var price = new PriceType { PriceAmount = new PriceAmountType(amount) { CurrencyID = currencyCode } };
        if (baseQuantity is { } quantity)
        {
            price.BaseQuantity = new BaseQuantityType(quantity) { UnitCode = string.IsNullOrEmpty(baseQuantityUnitCode) ? null : baseQuantityUnitCode };
        }

        return price;
    }

    /// <summary>A postal address of only a country code.</summary>
    public static AddressType CountryAddress(string countryCode) =>
        new() { Country = new CountryType { IdentificationCode = new IdentificationCodeType(countryCode) } };

    /// <summary>A party tax scheme of a company ID and the tax scheme <c>VAT</c>.</summary>
    public static PartyTaxSchemeType VatScheme(string companyId) =>
        new() { CompanyID = new CompanyIDType(companyId), TaxScheme = new TaxSchemeType { ID = new IDType("VAT") } };

    /// <summary>The company ID of the first party tax scheme of the tax scheme <c>VAT</c> (case and spaces ignored); <c>null</c> if none.</summary>
    public static string? VatCompanyId(PartyType party)
    {
        ArgumentNullException.ThrowIfNull(party);
        return party.PartyTaxScheme.FirstOrDefault(s => string.Equals(s.TaxScheme?.ID?.Value?.Trim(), "VAT", StringComparison.OrdinalIgnoreCase))?.CompanyID?.Value;
    }
}
