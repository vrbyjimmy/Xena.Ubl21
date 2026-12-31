using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Builders.Parts;
using Xena.Ubl21.Tdd.Sk.V10;

namespace Xena.Ubl21.Tdd.Sk.Builders;

/// <summary>Builds a line of the reported document of the Slovak TDD 1.1.0, by hand or from an invoice or credit note line.</summary>
public sealed class SkTdd110DocumentLineBuilder : TddBuilder<DocumentLineType>
{
    private const string ErrorPrefix = "Error in Peppol SK TDD 1.1.0 DocumentLine builder: ";

    /// <summary>Makes a builder of a line, for the amounts in the currency of the document.</summary>
    public SkTdd110DocumentLineBuilder(string? documentCurrencyCode)
    {
        DocumentCurrencyCode = documentCurrencyCode;
    }

    /// <summary>The currency of the amounts.</summary>
    public string? DocumentCurrencyCode { get; }

    /// <summary>The ID of the line.</summary>
    public string? Id { get; set; }

    /// <summary>The note of the line; optional.</summary>
    public string? Note { get; set; }

    /// <summary>The quantity.</summary>
    public decimal? Quantity { get; set; }

    /// <summary>The unit of <see cref="Quantity"/>.</summary>
    public string? QuantityUnit { get; set; }

    /// <summary>The net amount of the line.</summary>
    public decimal? LineExtensionAmount { get; set; }

    /// <summary>The start of the invoice period of the line; optional.</summary>
    public DateOnly? InvoicePeriodStart { get; set; }

    /// <summary>The end of the invoice period of the line; optional.</summary>
    public DateOnly? InvoicePeriodEnd { get; set; }

    /// <summary>The description code of the invoice period of the line; optional.</summary>
    public string? InvoicePeriodDescriptionCode { get; set; }

    /// <summary>The allowances and charges of the line.</summary>
    public List<AllowanceChargeType> AllowanceCharges { get; } = [];

    /// <summary>The item.</summary>
    public ItemType? Item { get; set; }

    /// <summary>The net price.</summary>
    public decimal? PriceAmount { get; set; }

    /// <summary>The base quantity of the price; optional.</summary>
    public decimal? PriceBaseQuantity { get; set; }

    /// <summary>The unit of <see cref="PriceBaseQuantity"/>; optional, the same as <see cref="QuantityUnit"/>.</summary>
    public string? PriceBaseQuantityUnitCode { get; set; }

    /// <summary>Adds an allowance or charge built by a <see cref="TddAllowanceChargeBuilder"/> (left out when incomplete).</summary>
    public SkTdd110DocumentLineBuilder AddAllowanceCharge(Action<TddAllowanceChargeBuilder> configure)
    {
        if (Configure<TddAllowanceChargeBuilder, AllowanceChargeType>(new(SkTdd110Builder.PartProfile, DocumentCurrencyCode), configure).Build() is { } allowanceCharge)
        {
            AllowanceCharges.Add(allowanceCharge);
        }

        return this;
    }

    /// <summary>Builds the item by a <see cref="TddItemBuilder"/> (<c>null</c> when incomplete).</summary>
    public SkTdd110DocumentLineBuilder WithItem(Action<TddItemBuilder> configure)
    {
        Item = Configure<TddItemBuilder, ItemType>(new(SkTdd110Builder.PartProfile), configure).Build();
        return this;
    }

    /// <summary>Takes the fields of an invoice line (the allowances and charges without their tax category).</summary>
    public SkTdd110DocumentLineBuilder InitFromInvoiceLine(InvoiceLineType line)
    {
        ArgumentNullException.ThrowIfNull(line);
        InitFrom(line.ID, line.Note, line.InvoicedQuantity, line.LineExtensionAmount, line.InvoicePeriod, line.AllowanceCharge, line.Item, line.Price);
        return this;
    }

    /// <summary>Takes the fields of a credit note line (the allowances and charges without their tax category).</summary>
    public SkTdd110DocumentLineBuilder InitFromCreditNoteLine(CreditNoteLineType line)
    {
        ArgumentNullException.ThrowIfNull(line);
        InitFrom(line.ID, line.Note, line.CreditedQuantity, line.LineExtensionAmount, line.InvoicePeriod, line.AllowanceCharge, line.Item, line.Price);
        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var ok = TddBuilderChecks.Required(log, ErrorPrefix, "ID", Id);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "Quantity", Quantity);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "QuantityUnit", QuantityUnit);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "LineExtensionAmount", LineExtensionAmount);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "Item", Item);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "PriceAmount", PriceAmount);
        if (!string.IsNullOrEmpty(PriceBaseQuantityUnitCode))
        {
            if (PriceBaseQuantity is null)
            {
                log.Error(ErrorPrefix + "PriceBaseQuantityUnitCode is provided but PriceBaseQuantity is missing");
                ok = false;
            }
            else if (!string.IsNullOrEmpty(QuantityUnit) && PriceBaseQuantityUnitCode != QuantityUnit)
            {
                log.Error(ErrorPrefix + $"PriceBaseQuantityUnitCode '{PriceBaseQuantityUnitCode}' must be the same as QuantityUnit '{QuantityUnit}'");
                ok = false;
            }
        }

        return ok;
    }

    /// <inheritdoc/>
    protected override DocumentLineType Create()
    {
        var line = new DocumentLineType
        {
            ID = new IDType(Id!),
            InvoicedQuantity = new InvoicedQuantityType(Quantity!.Value) { UnitCode = QuantityUnit },
            LineExtensionAmount = new LineExtensionAmountType(LineExtensionAmount!.Value) { CurrencyID = DocumentCurrencyCode },
            InvoicePeriod = TddUblParts.Of(InvoicePeriodStart, InvoicePeriodEnd, InvoicePeriodDescriptionCode),
            AllowanceCharge = [.. AllowanceCharges],
            Item = Item,
            Price = TddUblParts.Price(PriceAmount!.Value, DocumentCurrencyCode, PriceBaseQuantity, PriceBaseQuantityUnitCode),
        };
        if (!string.IsNullOrEmpty(Note))
        {
            line.Note = new NoteType(Note);
        }

        return line;
    }

    private void InitFrom(IDType? id, List<NoteType> notes, UnqualifiedDataTypes.QuantityType? quantity, LineExtensionAmountType? lineExtensionAmount, List<PeriodType> periods,
        List<AllowanceChargeType> allowanceCharges, ItemType? item, PriceType? price)
    {
        Id = id?.Value;
        if (notes.Count > 0)
        {
            Note = notes[0].Value;
        }

        if (quantity is not null)
        {
            Quantity = quantity.Value;
            QuantityUnit = quantity.UnitCode;
        }

        LineExtensionAmount = lineExtensionAmount?.Value;
        if (periods.Count > 0)
        {
            InvoicePeriodStart = periods[0].StartDate?.Value.Date;
            InvoicePeriodEnd = periods[0].EndDate?.Value.Date;
            if (periods[0].DescriptionCode.Count > 0)
            {
                InvoicePeriodDescriptionCode = periods[0].DescriptionCode[0].Value;
            }
        }

        foreach (var allowanceCharge in allowanceCharges)
        {
            AddAllowanceCharge(a =>
            {
                a.InitFromUbl(allowanceCharge);
                a.TaxCategory = null;
            });
        }

        if (item is not null)
        {
            WithItem(i => i.InitFromUbl(item));
        }

        if (price is not null)
        {
            PriceAmount = price.PriceAmount?.Value;
            PriceBaseQuantity = price.BaseQuantity?.Value;
            PriceBaseQuantityUnitCode = price.BaseQuantity?.UnitCode;
        }
    }
}
