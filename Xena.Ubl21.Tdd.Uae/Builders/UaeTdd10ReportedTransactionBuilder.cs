using System.Xml;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.CommonExtensionComponents;
using Xena.Ubl21.Documents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Uae.V10;
using MonetaryTotalType = Xena.Ubl21.Tdd.Uae.V10.MonetaryTotalType;

namespace Xena.Ubl21.Tdd.Uae.Builders;

/// <summary>
/// Builds the reported transaction of a Peppol UAE Tax Data Document 1.0: the fields of the reported document, its custom contents and
/// the source document (the whole invoice or credit note). <see cref="InitFromInvoice"/> and <see cref="InitFromCreditNote"/> take all
/// of them from a UBL document.
/// </summary>
public sealed class UaeTdd10ReportedTransactionBuilder : TddBuilder<ReportedTransactionType>
{
    /// <summary>The ID of the custom content of the total amount including VAT in AED (BTAE-20).</summary>
    public const string CustomContentIdBtae20 = "BTAE-20";

    /// <summary>The document type code of the additional document reference that carries BTAE-20.</summary>
    public const string DocumentTypeCodeAedTotalInclVat = "aedtotal-incl-vat";

    private const string ErrorPrefix = "Error in Peppol UAE TDD 1.0 ReportedTransaction builder: ";
    private const string WarningPrefix = "Warning in Peppol UAE TDD 1.0 ReportedTransaction builder: ";

    /// <summary>Makes a builder for a TDD of a type (for a failed TDD the reported document is optional).</summary>
    public UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode documentTypeCode)
    {
        TddDocumentTypeCode = documentTypeCode;
    }

    /// <summary>The type of the TDD the transaction is reported by.</summary>
    public UaeTddDocumentTypeCode TddDocumentTypeCode { get; }

    /// <summary>The unique ID of the transport header (SBDH) of the reported document; optional.</summary>
    public string? TransportHeaderId { get; set; }

    /// <summary>The customization ID of the reported document.</summary>
    public string? CustomizationId { get; set; }

    /// <summary>The profile ID of the reported document.</summary>
    public string? ProfileId { get; set; }

    /// <summary>The ID (number) of the reported document.</summary>
    public string? Id { get; set; }

    /// <summary>The UUID of the reported document.</summary>
    public string? Uuid { get; set; }

    /// <summary>The issue date of the reported document.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>The issue time of the reported document; optional. Written with milliseconds at most, UTC if it has no offset.</summary>
    public XmlOffsetTime? IssueTime { get; set; }

    /// <summary>The type code of the reported document (as <c>380</c>).</summary>
    public string? DocumentTypeCode { get; set; }

    /// <summary>The currency of the reported document.</summary>
    public string? DocumentCurrencyCode { get; set; }

    /// <summary>The tax currency of the reported document; optional, needs <see cref="TaxTotalAmountTaxCurrency"/>.</summary>
    public string? TaxCurrencyCode { get; set; }

    /// <summary>The tax identifier of the seller (optional for the document types 480 and 81).</summary>
    public string? SellerTaxId { get; set; }

    /// <summary>The scheme of <see cref="SellerTaxId"/> (as <c>VAT</c>).</summary>
    public string? SellerTaxSchemeId { get; set; }

    /// <summary>A second tax identifier of the seller; optional.</summary>
    public string? SellerAdditionalTaxId { get; set; }

    /// <summary>The scheme of <see cref="SellerAdditionalTaxId"/>; exactly one of it and <see cref="SellerTaxSchemeId"/> must be <c>VAT</c>.</summary>
    public string? SellerAdditionalTaxSchemeId { get; set; }

    /// <summary>The registration name of the seller.</summary>
    public string? SellerName { get; set; }

    /// <summary>The identifier of the buyer; optional.</summary>
    public string? BuyerId { get; set; }

    /// <summary>The scheme of <see cref="BuyerId"/>; optional.</summary>
    public string? BuyerIdSchemeId { get; set; }

    /// <summary>The tax identifier of the buyer; optional.</summary>
    public string? BuyerTaxId { get; set; }

    /// <summary>The registration name of the buyer.</summary>
    public string? BuyerName { get; set; }

    /// <summary>The tax total in the document currency.</summary>
    public decimal? TaxTotalAmountDocumentCurrency { get; set; }

    /// <summary>The tax total in the tax currency; optional, needs <see cref="TaxCurrencyCode"/>.</summary>
    public decimal? TaxTotalAmountTaxCurrency { get; set; }

    /// <summary>The total amount without VAT.</summary>
    public decimal? TaxExclusiveTotalAmount { get; set; }

    /// <summary>The custom contents (as BTAE-20).</summary>
    public List<UaeTdd10CustomContent> CustomContents { get; } = [];

    /// <summary>The source document: the XML element of a UBL 2.1 invoice or credit note.</summary>
    public XmlElement? SourceDocument { get; set; }

    /// <summary>Adds a custom content.</summary>
    public UaeTdd10ReportedTransactionBuilder AddCustomContent(UaeTdd10CustomContent customContent)
    {
        ArgumentNullException.ThrowIfNull(customContent);
        CustomContents.Add(customContent);
        return this;
    }

    /// <summary>Sets the issue date and time of the reported document of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public UaeTdd10ReportedTransactionBuilder SetIssueDateTime(DateTimeOffset? dateTime)
    {
        IssueDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        IssueTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>
    /// Takes every field of an invoice: its IDs, dates, codes, seller and buyer, tax totals, the BTAE-20 custom content (of the
    /// additional document reference <c>aedtotal-incl-vat</c>) and the invoice itself as the source document (without the content of its
    /// attachments).
    /// </summary>
    public UaeTdd10ReportedTransactionBuilder InitFromInvoice(InvoiceType invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        InitFrom(invoice.CustomizationID, invoice.ProfileID, invoice.ID, invoice.UUID, invoice.IssueDate, invoice.IssueTime,
            invoice.InvoiceTypeCode?.Value, invoice.DocumentCurrencyCode?.Value, invoice.TaxCurrencyCode?.Value,
            invoice.AccountingSupplierParty, invoice.AccountingCustomerParty, invoice.TaxTotal, invoice.LegalMonetaryTotal,
            invoice.AdditionalDocumentReference);
        SourceDocument = TddSourceDocuments.ElementOf(invoice);
        return this;
    }

    /// <summary>Takes every field of a credit note, as <see cref="InitFromInvoice"/> of an invoice.</summary>
    public UaeTdd10ReportedTransactionBuilder InitFromCreditNote(CreditNoteType creditNote)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        InitFrom(creditNote.CustomizationID, creditNote.ProfileID, creditNote.ID, creditNote.UUID, creditNote.IssueDate, creditNote.IssueTime,
            creditNote.CreditNoteTypeCode?.Value, creditNote.DocumentCurrencyCode?.Value, creditNote.TaxCurrencyCode?.Value,
            creditNote.AccountingSupplierParty, creditNote.AccountingCustomerParty, creditNote.TaxTotal, creditNote.LegalMonetaryTotal,
            creditNote.AdditionalDocumentReference);
        SourceDocument = TddSourceDocuments.ElementOf(creditNote);
        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        // the fields of the reported document: not needed by a failed TDD
        var documentLog = new TddBuildLog();
        var documentOk = CheckReportedDocument(documentLog);
        var ok = documentOk || TddDocumentTypeCode == UaeTddDocumentTypeCode.Failed;
        foreach (var message in documentLog.Messages)
        {
            // a failed TDD is made without the incomplete reported document: its problems are warnings then
            log.Add(ok ? message with { Severity = TddBuildSeverity.Warning } : message);
        }

        if (SourceDocument is null)
        {
            log.Error(ErrorPrefix + "SourceDocument is missing");
            ok = false;
        }
        else if (!TddSourceDocuments.IsInvoiceOrCreditNote(SourceDocument))
        {
            log.Error(ErrorPrefix + "SourceDocument must be a UBL 2.1 Invoice or CreditNote");
            ok = false;
        }

        return ok;
    }

    /// <inheritdoc/>
    protected override ReportedTransactionType Create()
    {
        var result = new ReportedTransactionType();
        if (!string.IsNullOrEmpty(TransportHeaderId))
        {
            result.TransportHeaderID = new TransportHeaderIDType(TransportHeaderId);
        }

        // the reported document is optional for a failed TDD (made only when its fields are complete)
        if (TddDocumentTypeCode != UaeTddDocumentTypeCode.Failed || CheckReportedDocument(new TddBuildLog()))
        {
            result.ReportedDocument = CreateReportedDocument();
        }

        foreach (var content in CustomContents)
        {
            result.CustomContent.Add(new CustomContentType { ID = new IDType(content.Id), ValueElement = new CommonBasicComponents.ValueType(content.Value) });
        }

        result.SourceDocument = new UBLExtensionType { ExtensionContent = new ExtensionContentType { Any = SourceDocument } };
        return result;
    }

    private void InitFrom(CustomizationIDType? customizationId, ProfileIDType? profileId, IDType? id, UUIDType? uuid, IssueDateType? issueDate,
        IssueTimeType? issueTime, string? typeCode, string? documentCurrency, string? taxCurrency, SupplierPartyType? supplier,
        CustomerPartyType? customer, List<TaxTotalType> taxTotals, CommonAggregateComponents.MonetaryTotalType? legalMonetaryTotal,
        List<DocumentReferenceType> additionalDocumentReferences)
    {
        CustomizationId = customizationId?.Value;
        ProfileId = profileId?.Value;
        Id = id?.Value;
        Uuid = uuid?.Value;
        IssueDate = issueDate?.Value.Date;
        IssueTime = issueTime?.Value;
        DocumentTypeCode = typeCode;
        DocumentCurrencyCode = documentCurrency;
        // A tax currency equal to the document currency is no tax currency: its tax total is the one of the document currency.
        TaxCurrencyCode = taxCurrency == documentCurrency ? null : taxCurrency;

        if (supplier?.Party is { } seller)
        {
            if (seller.PartyTaxScheme.Count > 0)
            {
                SellerTaxId = seller.PartyTaxScheme[0].CompanyID?.Value;
                if (seller.PartyTaxScheme[0].TaxScheme is { } scheme)
                {
                    SellerTaxSchemeId = scheme.ID?.Value;
                }
            }

            if (seller.PartyTaxScheme.Count > 1)
            {
                SellerAdditionalTaxId = seller.PartyTaxScheme[1].CompanyID?.Value;
                if (seller.PartyTaxScheme[1].TaxScheme is { } scheme)
                {
                    SellerAdditionalTaxSchemeId = scheme.ID?.Value;
                }
            }

            if (seller.PartyLegalEntity.Count > 0)
            {
                SellerName = seller.PartyLegalEntity[0].RegistrationName?.Value;
            }
        }

        if (customer?.Party is { } buyer)
        {
            if (buyer.PartyIdentification.Count > 0 && buyer.PartyIdentification[0].ID is { } buyerId)
            {
                BuyerId = buyerId.Value;
                BuyerIdSchemeId = buyerId.SchemeID;
            }

            if (buyer.PartyTaxScheme.Count > 0)
            {
                BuyerTaxId = buyer.PartyTaxScheme[0].CompanyID?.Value;
            }

            if (buyer.PartyLegalEntity.Count > 0)
            {
                BuyerName = buyer.PartyLegalEntity[0].RegistrationName?.Value;
            }
        }

        if (DocumentCurrencyCode is not null)
        {
            TaxTotalAmountDocumentCurrency = taxTotals.FirstOrDefault(t => t.TaxAmount?.CurrencyID == DocumentCurrencyCode)?.TaxAmount?.Value;
        }

        if (TaxCurrencyCode is not null)
        {
            TaxTotalAmountTaxCurrency = taxTotals.FirstOrDefault(t => t.TaxAmount?.CurrencyID == TaxCurrencyCode)?.TaxAmount?.Value;
        }

        if (legalMonetaryTotal is not null)
        {
            TaxExclusiveTotalAmount = legalMonetaryTotal.TaxExclusiveAmount?.Value;
        }

        AddBtae20(additionalDocumentReferences);
    }

    private void AddBtae20(List<DocumentReferenceType> references)
    {
        if (CustomContents.Any(c => c.Id == CustomContentIdBtae20))
        {
            return;
        }

        foreach (var reference in references)
        {
            if (reference.DocumentTypeCode?.Value == DocumentTypeCodeAedTotalInclVat && reference.DocumentDescription.Count > 0)
            {
                var value = reference.DocumentDescription[0].Value?.Trim();
                if (!string.IsNullOrEmpty(value))
                {
                    CustomContents.Add(new UaeTdd10CustomContent(CustomContentIdBtae20, value));
                    break;
                }
            }
        }
    }

    private bool CheckReportedDocument(TddBuildLog log)
    {
        // TransportHeaderID and IssueTime are optional
        var ok = TddBuilderChecks.Required(log, ErrorPrefix, "CustomizationID", CustomizationId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ProfileID", ProfileId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ID", Id);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "UUID", Uuid);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueDate", IssueDate);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentTypeCode", DocumentTypeCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentCurrencyCode", DocumentCurrencyCode);

        // the tax identifier of the seller may be left out for 'Out of scope of VAT' (480) and 'Credit note related to goods or services' (81)
        var sellerTaxOptional = DocumentTypeCode is "480" or "81";
        var sellerTaxPresent = !string.IsNullOrEmpty(SellerTaxId) || !string.IsNullOrEmpty(SellerTaxSchemeId);
        if (!sellerTaxOptional || sellerTaxPresent)
        {
            ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerTaxID", SellerTaxId);
            ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerTaxSchemeID", SellerTaxSchemeId);
        }

        if (!string.IsNullOrEmpty(SellerAdditionalTaxId) || !string.IsNullOrEmpty(SellerAdditionalTaxSchemeId))
        {
            if (!sellerTaxPresent)
            {
                log.Error(ErrorPrefix +
                    "SellerAdditionalTaxID and SellerAdditionalTaxSchemeID can only be used if SellerTaxID and SellerTaxSchemeID are also present");
                ok = false;
            }

            ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerAdditionalTaxID", SellerAdditionalTaxId);
            ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerAdditionalTaxSchemeID", SellerAdditionalTaxSchemeId);
            if ((SellerTaxSchemeId == "VAT") == (SellerAdditionalTaxSchemeId == "VAT"))
            {
                log.Error(ErrorPrefix + "Exactly one of SellerTaxSchemeID and SellerAdditionalTaxSchemeID must be 'VAT'");
                ok = false;
            }
        }

        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerName", SellerName);
        if (!string.IsNullOrEmpty(BuyerIdSchemeId) && string.IsNullOrEmpty(BuyerId))
        {
            log.Warning(WarningPrefix + "BuyerIDSchemeID can only be used if BuyerID is also present");
        }

        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "BuyerName", BuyerName);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "TaxTotalAmountDocumentCurrency", TaxTotalAmountDocumentCurrency);
        if (TaxTotalAmountTaxCurrency is not null && string.IsNullOrEmpty(TaxCurrencyCode))
        {
            log.Error(ErrorPrefix + "If TaxTotalAmountTaxCurrency is provided, TaxCurrencyCode must also be provided");
            ok = false;
        }
        else if (TaxTotalAmountTaxCurrency is null && !string.IsNullOrEmpty(TaxCurrencyCode))
        {
            log.Error(ErrorPrefix + "If TaxCurrencyCode is provided, TaxTotalAmountTaxCurrency must also be provided");
            ok = false;
        }

        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "TaxExclusiveTotalAmount", TaxExclusiveTotalAmount);
        return ok;
    }

    private ReportedDocumentType CreateReportedDocument()
    {
        var document = new ReportedDocumentType();
        if (!string.IsNullOrEmpty(CustomizationId))
        {
            document.CustomizationID = new CustomizationIDType(CustomizationId);
        }

        if (!string.IsNullOrEmpty(ProfileId))
        {
            document.ProfileID = new ProfileIDType(ProfileId);
        }

        document.ID = new IDType(Id ?? string.Empty);
        if (!string.IsNullOrEmpty(Uuid))
        {
            document.UUID = new UUIDType(Uuid);
        }

        if (IssueDate is { } issueDate)
        {
            document.IssueDate = new IssueDateType(issueDate);
        }

        if (TddBuilderChecks.WithMillisAndOffset(IssueTime) is { } issueTime)
        {
            document.IssueTime = new IssueTimeType(issueTime);
        }

        if (!string.IsNullOrEmpty(DocumentTypeCode))
        {
            document.DocumentTypeCode = new ReferencedDocumentTypeCodeType(DocumentTypeCode);
        }

        if (!string.IsNullOrEmpty(DocumentCurrencyCode))
        {
            document.DocumentCurrencyCode = new DocumentCurrencyCodeType(DocumentCurrencyCode);
        }

        if (!string.IsNullOrEmpty(TaxCurrencyCode))
        {
            document.TaxCurrencyCode = new TaxCurrencyCodeType(TaxCurrencyCode);
        }

        var seller = new PartyType();
        if (!string.IsNullOrEmpty(SellerTaxId))
        {
            seller.PartyTaxScheme.Add(TaxScheme(SellerTaxId, SellerTaxSchemeId));
        }

        if (!string.IsNullOrEmpty(SellerAdditionalTaxId))
        {
            seller.PartyTaxScheme.Add(TaxScheme(SellerAdditionalTaxId, SellerAdditionalTaxSchemeId));
        }

        seller.PartyLegalEntity.Add(new PartyLegalEntityType { RegistrationName = new RegistrationNameType(SellerName!) });
        document.AccountingSupplierParty = new SupplierPartyType { Party = seller };

        var buyer = new PartyType();
        if (!string.IsNullOrEmpty(BuyerId))
        {
            var buyerId = new IDType(BuyerId);
            if (!string.IsNullOrEmpty(BuyerIdSchemeId))
            {
                buyerId.SchemeID = BuyerIdSchemeId;
            }

            buyer.PartyIdentification.Add(new PartyIdentificationType { ID = buyerId });
        }

        if (!string.IsNullOrEmpty(BuyerTaxId))
        {
            // the TaxScheme is required
            buyer.PartyTaxScheme.Add(new PartyTaxSchemeType { CompanyID = new CompanyIDType(BuyerTaxId), TaxScheme = new TaxSchemeType() });
        }

        buyer.PartyLegalEntity.Add(new PartyLegalEntityType { RegistrationName = new RegistrationNameType(BuyerName!) });
        document.AccountingCustomerParty = new CustomerPartyType { Party = buyer };

        document.TaxTotal.Add(new TaxTotalType { TaxAmount = new TaxAmountType(TaxTotalAmountDocumentCurrency!.Value) { CurrencyID = DocumentCurrencyCode } });
        if (TaxTotalAmountTaxCurrency is { } taxCurrencyAmount)
        {
            document.TaxTotal.Add(new TaxTotalType { TaxAmount = new TaxAmountType(taxCurrencyAmount) { CurrencyID = TaxCurrencyCode } });
        }

        document.MonetaryTotal.Add(new MonetaryTotalType
        {
            TaxExclusiveAmount = new TaxExclusiveAmountType(TaxExclusiveTotalAmount!.Value) { CurrencyID = DocumentCurrencyCode },
        });
        return document;
    }

    private static PartyTaxSchemeType TaxScheme(string companyId, string? schemeId) => new()
    {
        CompanyID = new CompanyIDType(companyId),
        TaxScheme = new TaxSchemeType { ID = schemeId is null ? null : new IDType(schemeId) },
    };
}
