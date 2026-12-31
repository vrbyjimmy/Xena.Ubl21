using System.Xml;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.CommonExtensionComponents;
using Xena.Ubl21.Documents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Om.V10;
using MonetaryTotalType = Xena.Ubl21.Tdd.Om.V10.MonetaryTotalType;

namespace Xena.Ubl21.Tdd.Om.Builders;

/// <summary>
/// Builds the reported transaction of a Peppol Oman Tax Data Document 1.0: when the document was received, the fields of the reported
/// document, its custom contents and the source document (the whole invoice or credit note). <see cref="InitFromInvoice"/> and
/// <see cref="InitFromCreditNote"/> take the fields of the document from a UBL document; the received date and time are set by hand.
/// </summary>
public sealed class OmTdd10ReportedTransactionBuilder : TddBuilder<ReportedTransactionType>
{
    private const string ErrorPrefix = "Error in Peppol OM TDD 1.0 ReportedTransaction builder: ";
    private const string WarningPrefix = "Warning in Peppol OM TDD 1.0 ReportedTransaction builder: ";

    /// <summary>The unique ID of the transport header (SBDH) of the reported document; optional.</summary>
    public string? TransportHeaderId { get; set; }

    /// <summary>The date the reported document was received.</summary>
    public DateOnly? ReceivedDate { get; set; }

    /// <summary>The time the reported document was received. Written with milliseconds at most, UTC if it has no offset.</summary>
    public XmlOffsetTime? ReceivedTime { get; set; }

    /// <summary>The customization ID of the reported document.</summary>
    public string? CustomizationId { get; set; }

    /// <summary>The profile ID of the reported document.</summary>
    public string? ProfileId { get; set; }

    /// <summary>The ID (number) of the reported document.</summary>
    public string? Id { get; set; }

    /// <summary>The UUID of the reported document (of <see cref="OmInvoiceUuid"/> when the document has none).</summary>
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

    /// <summary>The registration name of the seller.</summary>
    public string? SellerName { get; set; }

    /// <summary>The tax identifier of the seller.</summary>
    public string? SellerTaxId { get; set; }

    /// <summary>The scheme of <see cref="SellerTaxId"/> (as <c>VAT</c>).</summary>
    public string? SellerTaxSchemeId { get; set; }

    /// <summary>The registration name of the buyer.</summary>
    public string? BuyerName { get; set; }

    /// <summary>The identifier of the buyer; optional.</summary>
    public string? BuyerId { get; set; }

    /// <summary>The scheme of <see cref="BuyerId"/>; optional.</summary>
    public string? BuyerIdSchemeId { get; set; }

    /// <summary>The tax identifier of the buyer; optional.</summary>
    public string? BuyerTaxId { get; set; }

    /// <summary>
    /// The scheme of <see cref="BuyerTaxId"/> (as <c>VAT</c>); optional. The rules 1.0.2 need it with a buyer tax identifier (an addition
    /// of this port: the builder of phax writes an empty tax scheme).
    /// </summary>
    public string? BuyerTaxSchemeId { get; set; }

    /// <summary>The tax total in the document currency.</summary>
    public decimal? TaxTotalAmountDocumentCurrency { get; set; }

    /// <summary>The tax total in the tax currency; optional, needs <see cref="TaxCurrencyCode"/>.</summary>
    public decimal? TaxTotalAmountTaxCurrency { get; set; }

    /// <summary>The total amount without VAT.</summary>
    public decimal? TaxExclusiveTotalAmount { get; set; }

    /// <summary>The custom contents.</summary>
    public List<OmTdd10CustomContent> CustomContents { get; } = [];

    /// <summary>The source document: the XML element of a UBL 2.1 invoice or credit note.</summary>
    public XmlElement? SourceDocument { get; set; }

    /// <summary>Adds a custom content.</summary>
    public OmTdd10ReportedTransactionBuilder AddCustomContent(OmTdd10CustomContent customContent)
    {
        ArgumentNullException.ThrowIfNull(customContent);
        CustomContents.Add(customContent);
        return this;
    }

    /// <summary>Sets the received date and time of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public OmTdd10ReportedTransactionBuilder SetReceivedDateTime(DateTimeOffset? dateTime)
    {
        ReceivedDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        ReceivedTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>Sets the issue date and time of the reported document of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public OmTdd10ReportedTransactionBuilder SetIssueDateTime(DateTimeOffset? dateTime)
    {
        IssueDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        IssueTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>
    /// Takes every field of an invoice: its IDs (the UUID of <see cref="OmInvoiceUuid"/> when it has none), dates, codes, seller and
    /// buyer, tax totals and the invoice itself as the source document (without the content of its attachments).
    /// </summary>
    public OmTdd10ReportedTransactionBuilder InitFromInvoice(InvoiceType invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        InitFrom(invoice.CustomizationID, invoice.ProfileID, invoice.ID, invoice.UUID, () => OmInvoiceUuid.Of(invoice), invoice.IssueDate,
            invoice.IssueTime, invoice.InvoiceTypeCode?.Value, invoice.DocumentCurrencyCode?.Value, invoice.TaxCurrencyCode?.Value,
            invoice.AccountingSupplierParty, invoice.AccountingCustomerParty, invoice.TaxTotal, invoice.LegalMonetaryTotal);
        SourceDocument = TddSourceDocuments.ElementOf(invoice);
        return this;
    }

    /// <summary>Takes every field of a credit note, as <see cref="InitFromInvoice"/> of an invoice.</summary>
    public OmTdd10ReportedTransactionBuilder InitFromCreditNote(CreditNoteType creditNote)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        InitFrom(creditNote.CustomizationID, creditNote.ProfileID, creditNote.ID, creditNote.UUID, () => OmInvoiceUuid.Of(creditNote),
            creditNote.IssueDate, creditNote.IssueTime, creditNote.CreditNoteTypeCode?.Value, creditNote.DocumentCurrencyCode?.Value,
            creditNote.TaxCurrencyCode?.Value, creditNote.AccountingSupplierParty, creditNote.AccountingCustomerParty, creditNote.TaxTotal,
            creditNote.LegalMonetaryTotal);
        SourceDocument = TddSourceDocuments.ElementOf(creditNote);
        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var ok = TddBuilderChecks.Required(log, ErrorPrefix, "ReceivedDate", ReceivedDate);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReceivedTime", ReceivedTime);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "CustomizationID", CustomizationId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ProfileID", ProfileId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ID", Id);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "UUID", Uuid);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueDate", IssueDate);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentTypeCode", DocumentTypeCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentCurrencyCode", DocumentCurrencyCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerName", SellerName);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerTaxID", SellerTaxId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "SellerTaxSchemeID", SellerTaxSchemeId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "BuyerName", BuyerName);
        if (!string.IsNullOrEmpty(BuyerIdSchemeId) && string.IsNullOrEmpty(BuyerId))
        {
            log.Warning(WarningPrefix + "BuyerIDSchemeID can only be used if BuyerID is also present");
        }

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

        result.IssueDate = new IssueDateType(ReceivedDate!.Value);
        result.IssueTime = new IssueTimeType(TddBuilderChecks.WithMillisAndOffset(ReceivedTime)!.Value);

        var document = new ReportedDocumentType
        {
            CustomizationID = new CustomizationIDType(CustomizationId!),
            ProfileID = new ProfileIDType(ProfileId!),
            ID = new IDType(Id!),
            UUID = new UUIDType(Uuid!),
            IssueDate = new IssueDateType(IssueDate!.Value),
            DocumentTypeCode = new ReferencedDocumentTypeCodeType(DocumentTypeCode!),
            DocumentCurrencyCode = new DocumentCurrencyCodeType(DocumentCurrencyCode!),
        };
        if (TddBuilderChecks.WithMillisAndOffset(IssueTime) is { } issueTime)
        {
            document.IssueTime = new IssueTimeType(issueTime);
        }

        if (!string.IsNullOrEmpty(TaxCurrencyCode))
        {
            document.TaxCurrencyCode = new TaxCurrencyCodeType(TaxCurrencyCode);
        }

        var seller = new PartyType();
        seller.PartyTaxScheme.Add(new PartyTaxSchemeType
        {
            CompanyID = new CompanyIDType(SellerTaxId!),
            TaxScheme = new TaxSchemeType { ID = new IDType(SellerTaxSchemeId!) },
        });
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
            buyer.PartyTaxScheme.Add(new PartyTaxSchemeType
            {
                CompanyID = new CompanyIDType(BuyerTaxId),
                TaxScheme = new TaxSchemeType { ID = string.IsNullOrEmpty(BuyerTaxSchemeId) ? null : new IDType(BuyerTaxSchemeId) },
            });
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
        result.ReportedDocument = document;

        foreach (var content in CustomContents)
        {
            result.CustomContent.Add(new CustomContentType { ID = new IDType(content.Id), ValueElement = new CommonBasicComponents.ValueType(content.Value) });
        }

        result.SourceDocument = new UBLExtensionType { ExtensionContent = new ExtensionContentType { Any = SourceDocument } };
        return result;
    }

    private void InitFrom(CustomizationIDType? customizationId, ProfileIDType? profileId, IDType? id, UUIDType? uuid, Func<Guid?> computedUuid,
        IssueDateType? issueDate, IssueTimeType? issueTime, string? typeCode, string? documentCurrency, string? taxCurrency,
        SupplierPartyType? supplier, CustomerPartyType? customer, List<TaxTotalType> taxTotals,
        CommonAggregateComponents.MonetaryTotalType? legalMonetaryTotal)
    {
        CustomizationId = customizationId?.Value;
        ProfileId = profileId?.Value;
        Id = id?.Value;
        Uuid = !string.IsNullOrEmpty(uuid?.Value) ? uuid.Value : computedUuid()?.ToString();
        IssueDate = issueDate?.Value.Date;
        IssueTime = issueTime?.Value;
        DocumentTypeCode = typeCode;
        DocumentCurrencyCode = documentCurrency;
        // A tax currency equal to the document currency is no tax currency: its tax total is the one of the document currency.
        TaxCurrencyCode = taxCurrency == documentCurrency ? null : taxCurrency;

        if (supplier?.Party is { } seller)
        {
            if (seller.PartyLegalEntity.Count > 0)
            {
                SellerName = seller.PartyLegalEntity[0].RegistrationName?.Value;
            }

            if (seller.PartyTaxScheme.Count > 0)
            {
                SellerTaxId = seller.PartyTaxScheme[0].CompanyID?.Value;
                if (seller.PartyTaxScheme[0].TaxScheme is { } scheme)
                {
                    SellerTaxSchemeId = scheme.ID?.Value;
                }
            }
        }

        if (customer?.Party is { } buyer)
        {
            if (buyer.PartyLegalEntity.Count > 0)
            {
                BuyerName = buyer.PartyLegalEntity[0].RegistrationName?.Value;
            }

            if (buyer.PartyIdentification.Count > 0 && buyer.PartyIdentification[0].ID is { } buyerId)
            {
                BuyerId = buyerId.Value;
                BuyerIdSchemeId = buyerId.SchemeID;
            }

            if (buyer.PartyTaxScheme.Count > 0)
            {
                BuyerTaxId = buyer.PartyTaxScheme[0].CompanyID?.Value;
                BuyerTaxSchemeId = buyer.PartyTaxScheme[0].TaxScheme?.ID?.Value;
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
    }
}
