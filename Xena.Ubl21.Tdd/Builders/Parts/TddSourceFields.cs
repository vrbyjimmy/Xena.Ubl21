using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.Documents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>The fields of the header of a UBL invoice or credit note the builders of the reported documents take, in one shape for both.</summary>
public sealed class TddSourceFields
{
    /// <summary>The fields of an invoice.</summary>
    public TddSourceFields(InvoiceType invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        CustomizationId = invoice.CustomizationID?.Value;
        ProfileId = invoice.ProfileID?.Value;
        Id = invoice.ID?.Value;
        Uuid = invoice.UUID?.Value;
        IssueDate = invoice.IssueDate?.Value.Date;
        IssueTime = invoice.IssueTime?.Value;
        DueDate = invoice.DueDate?.Value.Date;
        TypeCode = invoice.InvoiceTypeCode?.Value;
        Note = invoice.Note.Count > 0 ? invoice.Note[0].Value : null;
        TaxPointDate = invoice.TaxPointDate?.Value.Date;
        DocumentCurrencyCode = invoice.DocumentCurrencyCode?.Value;
        TaxCurrencyCode = invoice.TaxCurrencyCode?.Value;
        InvoicePeriod = invoice.InvoicePeriod.Count > 0 ? invoice.InvoicePeriod[0] : null;
        BillingReferences = invoice.BillingReference;
        Seller = invoice.AccountingSupplierParty?.Party;
        Buyer = invoice.AccountingCustomerParty?.Party;
        TaxRepresentative = invoice.TaxRepresentativeParty;
        ActualDeliveryDate = invoice.Delivery.Count > 0 ? invoice.Delivery[0].ActualDeliveryDate?.Value.Date : null;
        PaymentMeans = invoice.PaymentMeans;
        AllowanceCharges = invoice.AllowanceCharge;
        TaxTotals = invoice.TaxTotal;
        LegalMonetaryTotal = invoice.LegalMonetaryTotal;
        AdditionalDocumentReferences = invoice.AdditionalDocumentReference;
    }

    /// <summary>The fields of a credit note.</summary>
    public TddSourceFields(CreditNoteType creditNote)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        CustomizationId = creditNote.CustomizationID?.Value;
        ProfileId = creditNote.ProfileID?.Value;
        Id = creditNote.ID?.Value;
        Uuid = creditNote.UUID?.Value;
        IssueDate = creditNote.IssueDate?.Value.Date;
        IssueTime = creditNote.IssueTime?.Value;
        TypeCode = creditNote.CreditNoteTypeCode?.Value;
        Note = creditNote.Note.Count > 0 ? creditNote.Note[0].Value : null;
        TaxPointDate = creditNote.TaxPointDate?.Value.Date;
        DocumentCurrencyCode = creditNote.DocumentCurrencyCode?.Value;
        TaxCurrencyCode = creditNote.TaxCurrencyCode?.Value;
        InvoicePeriod = creditNote.InvoicePeriod.Count > 0 ? creditNote.InvoicePeriod[0] : null;
        BillingReferences = creditNote.BillingReference;
        Seller = creditNote.AccountingSupplierParty?.Party;
        Buyer = creditNote.AccountingCustomerParty?.Party;
        TaxRepresentative = creditNote.TaxRepresentativeParty;
        ActualDeliveryDate = creditNote.Delivery.Count > 0 ? creditNote.Delivery[0].ActualDeliveryDate?.Value.Date : null;
        PaymentMeans = creditNote.PaymentMeans;
        AllowanceCharges = creditNote.AllowanceCharge;
        TaxTotals = creditNote.TaxTotal;
        LegalMonetaryTotal = creditNote.LegalMonetaryTotal;
        AdditionalDocumentReferences = creditNote.AdditionalDocumentReference;
    }

    /// <summary>The customization ID.</summary>
    public string? CustomizationId { get; }

    /// <summary>The profile ID.</summary>
    public string? ProfileId { get; }

    /// <summary>The ID (number).</summary>
    public string? Id { get; }

    /// <summary>The UUID.</summary>
    public string? Uuid { get; }

    /// <summary>The issue date.</summary>
    public DateOnly? IssueDate { get; }

    /// <summary>The issue time.</summary>
    public XmlOffsetTime? IssueTime { get; }

    /// <summary>The due date (of an invoice; a credit note has it in its payment means).</summary>
    public DateOnly? DueDate { get; }

    /// <summary>The invoice or credit note type code.</summary>
    public string? TypeCode { get; }

    /// <summary>The first note.</summary>
    public string? Note { get; }

    /// <summary>The tax point date.</summary>
    public DateOnly? TaxPointDate { get; }

    /// <summary>The document currency.</summary>
    public string? DocumentCurrencyCode { get; }

    /// <summary>The tax currency.</summary>
    public string? TaxCurrencyCode { get; }

    /// <summary>The first invoice period.</summary>
    public PeriodType? InvoicePeriod { get; }

    /// <summary>The billing references.</summary>
    public IReadOnlyList<BillingReferenceType> BillingReferences { get; }

    /// <summary>The party of the seller.</summary>
    public PartyType? Seller { get; }

    /// <summary>The party of the buyer.</summary>
    public PartyType? Buyer { get; }

    /// <summary>The seller's tax representative.</summary>
    public PartyType? TaxRepresentative { get; }

    /// <summary>The actual delivery date of the first delivery.</summary>
    public DateOnly? ActualDeliveryDate { get; }

    /// <summary>The payment means.</summary>
    public IReadOnlyList<PaymentMeansType> PaymentMeans { get; }

    /// <summary>The allowances and charges of the document.</summary>
    public IReadOnlyList<AllowanceChargeType> AllowanceCharges { get; }

    /// <summary>The tax totals.</summary>
    public IReadOnlyList<TaxTotalType> TaxTotals { get; }

    /// <summary>The legal monetary total.</summary>
    public MonetaryTotalType? LegalMonetaryTotal { get; }

    /// <summary>The additional document references.</summary>
    public IReadOnlyList<DocumentReferenceType> AdditionalDocumentReferences { get; }

    /// <summary>The first tax total whose tax amount is in a currency; <c>null</c> if none.</summary>
    public TaxTotalType? TaxTotalOf(string currencyCode)
    {
        // Of two totals in one currency (the tax currency the document currency), the one with the VAT breakdown.
        var totals = TaxTotals.Where(t => t.TaxAmount?.CurrencyID == currencyCode).ToList();
        return totals.FirstOrDefault(t => t.TaxSubtotal.Count > 0) ?? totals.FirstOrDefault();
    }
}
