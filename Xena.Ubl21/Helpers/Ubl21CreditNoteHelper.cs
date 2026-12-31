using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.Documents;

namespace Xena.Ubl21.Helpers;

/// <summary>Makes an invoice of a credit note (a port of UBL21CreditNoteHelper of ph-ubl). No value or sign is changed.</summary>
public static class Ubl21CreditNoteHelper
{
    /// <summary>Credit note member name -> invoice member name.</summary>
    public static IReadOnlyDictionary<string, string> Renames { get; } = Ubl21InvoiceHelper.Renames.ToDictionary(r => r.Value, r => r.Key, StringComparer.Ordinal);

    /// <summary>An invoice of the members of the credit note (those the invoice has).</summary>
    public static InvoiceType CloneToInvoice(CreditNoteType creditNote) => UblConverter.Convert<InvoiceType>(creditNote, Renames);

    /// <summary>An invoice line of the members of the credit note line (those the invoice line has).</summary>
    public static InvoiceLineType CloneToInvoiceLine(CreditNoteLineType line) => UblConverter.Convert<InvoiceLineType>(line, Renames);
}
