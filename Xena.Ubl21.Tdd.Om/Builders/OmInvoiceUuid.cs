using System.Globalization;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.Documents;
using Xena.Ubl21.Tdd.Builders;

namespace Xena.Ubl21.Tdd.Om.Builders;

/// <summary>
/// The UUID of an invoice or credit note in Oman (when the document has none): a UUID of version 5 of the namespace
/// <see cref="Namespace"/> and the text "seller endpoint scheme, seller endpoint ID, type code, ID, issue date, tax total, total
/// including tax" (or, for the profit margin scheme, the total amount due of the <c>PM_TOTAL</c> document reference instead of the two
/// amounts), separated by one space.
/// </summary>
public static class OmInvoiceUuid
{
    /// <summary>The document type code of the additional document reference that holds the total amount due of the profit margin scheme.</summary>
    public const string DocumentTypeCodePmTotal = "PM_TOTAL";

    /// <summary>The namespace of the UUIDs of Peppol Oman.</summary>
    public static readonly Guid Namespace = new("e0bc4ac8-b025-46e5-a76d-0c893fc3027e");

    /// <summary>The text the UUID is made of (the parts trimmed, separated by one space).</summary>
    /// <exception cref="ArgumentException">A required part is empty: the amounts are required when there is no profit margin total.</exception>
    public static string Input(string sellerEndpointIdSchemeId, string sellerEndpointId, string documentTypeCode, string id, DateOnly issueDate,
        decimal? taxTotalAmount, decimal? taxInclusiveAmount, string? profitMarginTotalAmountDue)
    {
        var parts = new List<string>
        {
            NotEmpty(sellerEndpointIdSchemeId, nameof(sellerEndpointIdSchemeId)),
            NotEmpty(sellerEndpointId, nameof(sellerEndpointId)),
            NotEmpty(documentTypeCode, nameof(documentTypeCode)),
            NotEmpty(id, nameof(id)),
            issueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
        var profitMargin = profitMarginTotalAmountDue?.Trim();
        if (string.IsNullOrEmpty(profitMargin))
        {
            parts.Add((taxTotalAmount ?? throw new ArgumentNullException(nameof(taxTotalAmount))).ToString(CultureInfo.InvariantCulture));
            parts.Add((taxInclusiveAmount ?? throw new ArgumentNullException(nameof(taxInclusiveAmount))).ToString(CultureInfo.InvariantCulture));
        }
        else
        {
            parts.Add(profitMargin);
        }

        return string.Join(' ', parts);
    }

    /// <summary>The UUID of the parts of <see cref="Input"/>.</summary>
    public static Guid Of(string sellerEndpointIdSchemeId, string sellerEndpointId, string documentTypeCode, string id, DateOnly issueDate,
        decimal? taxTotalAmount, decimal? taxInclusiveAmount, string? profitMarginTotalAmountDue) =>
        Uuid5.FromUtf8(Namespace, Input(sellerEndpointIdSchemeId, sellerEndpointId, documentTypeCode, id, issueDate, taxTotalAmount,
            taxInclusiveAmount, profitMarginTotalAmountDue));

    /// <summary>The UUID of an invoice; <c>null</c> if a part it is made of is missing.</summary>
    public static Guid? Of(InvoiceType invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return Of(invoice.AccountingSupplierParty, invoice.InvoiceTypeCode?.Value, invoice.ID?.Value, invoice.IssueDate?.Value.Date,
            invoice.DocumentCurrencyCode?.Value?.Trim(), invoice.TaxTotal, invoice.LegalMonetaryTotal, invoice.AdditionalDocumentReference);
    }

    /// <summary>The UUID of a credit note; <c>null</c> if a part it is made of is missing.</summary>
    public static Guid? Of(CreditNoteType creditNote)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        return Of(creditNote.AccountingSupplierParty, creditNote.CreditNoteTypeCode?.Value, creditNote.ID?.Value, creditNote.IssueDate?.Value.Date,
            creditNote.DocumentCurrencyCode?.Value?.Trim(), creditNote.TaxTotal, creditNote.LegalMonetaryTotal, creditNote.AdditionalDocumentReference);
    }

    private static Guid? Of(SupplierPartyType? supplier, string? documentTypeCode, string? id, DateOnly? issueDate, string? documentCurrency,
        List<TaxTotalType> taxTotals, MonetaryTotalType? legalMonetaryTotal, List<DocumentReferenceType> additionalDocumentReferences)
    {
        var endpoint = supplier?.Party?.EndpointID;
        var schemeId = endpoint?.SchemeID?.Trim();
        var endpointId = endpoint?.Value?.Trim();
        var taxTotal = documentCurrency is null
            ? null
            : taxTotals.FirstOrDefault(t => t.TaxAmount is not null && t.TaxAmount.CurrencyID == documentCurrency)?.TaxAmount?.Value;
        var taxInclusive = legalMonetaryTotal?.TaxInclusiveAmount?.Value;
        var profitMargin = additionalDocumentReferences
            .Where(r => r.DocumentTypeCode?.Value?.Trim() == DocumentTypeCodePmTotal)
            .SelectMany(r => r.DocumentDescription)
            .Select(d => d.Value)
            .FirstOrDefault();
        if (string.IsNullOrEmpty(schemeId) || string.IsNullOrEmpty(endpointId) || string.IsNullOrEmpty(documentTypeCode?.Trim()) ||
            string.IsNullOrEmpty(id?.Trim()) || issueDate is null ||
            (string.IsNullOrEmpty(profitMargin?.Trim()) && (taxTotal is null || taxInclusive is null)))
        {
            return null;
        }

        return Of(schemeId, endpointId, documentTypeCode, id, issueDate.Value, taxTotal, taxInclusive, profitMargin);
    }

    private static string NotEmpty(string value, string name)
    {
        var trimmed = value?.Trim();
        ArgumentException.ThrowIfNullOrEmpty(trimmed, name);
        return trimmed;
    }
}
