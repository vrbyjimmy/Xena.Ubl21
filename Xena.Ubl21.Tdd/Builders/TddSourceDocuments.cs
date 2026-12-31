using System.Xml;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.Documents;

namespace Xena.Ubl21.Tdd.Builders;

/// <summary>The UBL invoice or credit note a Tax Data Document carries as its source document.</summary>
public static class TddSourceDocuments
{
    /// <summary>A copy of an invoice without the content of its attached documents (<c>cbc:EmbeddedDocumentBinaryObject</c>).</summary>
    public static InvoiceType WithoutEmbeddedDocuments(InvoiceType invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        var copy = invoice.Clone();
        RemoveEmbedded(copy.AdditionalDocumentReference);
        return copy;
    }

    /// <summary>A copy of a credit note without the content of its attached documents (<c>cbc:EmbeddedDocumentBinaryObject</c>).</summary>
    public static CreditNoteType WithoutEmbeddedDocuments(CreditNoteType creditNote)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        var copy = creditNote.Clone();
        RemoveEmbedded(copy.AdditionalDocumentReference);
        return copy;
    }

    /// <summary>
    /// The XML element of an invoice without the content of its attached documents, written without the check of the XML schema (so an
    /// invalid invoice can be reported too).
    /// </summary>
    public static XmlElement ElementOf(InvoiceType invoice)
    {
        var marshaller = Ubl21Marshaller.Invoice();
        marshaller.UseSchema = false;
        return marshaller.WriteToDocument(WithoutEmbeddedDocuments(invoice)).DocumentElement!;
    }

    /// <summary>
    /// The XML element of a credit note without the content of its attached documents, written without the check of the XML schema (so
    /// an invalid credit note can be reported too).
    /// </summary>
    public static XmlElement ElementOf(CreditNoteType creditNote)
    {
        var marshaller = Ubl21Marshaller.CreditNote();
        marshaller.UseSchema = false;
        return marshaller.WriteToDocument(WithoutEmbeddedDocuments(creditNote)).DocumentElement!;
    }

    /// <summary>Whether an element is a UBL 2.1 invoice or credit note.</summary>
    public static bool IsInvoiceOrCreditNote(XmlElement element)
    {
        ArgumentNullException.ThrowIfNull(element);
        return (element.LocalName == Ubl21DocumentTypes.Invoice.LocalName && element.NamespaceURI == Ubl21DocumentTypes.Invoice.NamespaceUri) ||
            (element.LocalName == Ubl21DocumentTypes.CreditNote.LocalName && element.NamespaceURI == Ubl21DocumentTypes.CreditNote.NamespaceUri);
    }

    private static void RemoveEmbedded(List<DocumentReferenceType> references)
    {
        foreach (var reference in references)
        {
            if (reference.Attachment is { } attachment)
            {
                attachment.EmbeddedDocumentBinaryObject = null;
            }
        }
    }
}
