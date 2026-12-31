using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Documents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Builders.Parts;
using Xena.Ubl21.Tdd.Vida.V110;
using MonetaryTotalType = Xena.Ubl21.Tdd.Vida.V110.MonetaryTotalType;

namespace Xena.Ubl21.Tdd.Vida.Builders;

/// <summary>
/// Builds the reported transaction of a Peppol ViDA Tax Data Document 1.1.0: the reported document with its header, parties, payment
/// means, allowances and charges, tax totals, monetary totals and lines. <see cref="InitFromInvoice"/> and <see cref="InitFromCreditNote"/>
/// take all of them from a UBL document. The UUID of the reported document is made of the seller's VAT identifier, the type code, the ID
/// and the issue date (<see cref="ViDAInvoiceUuid"/>). As the builder of phax, it writes no payment means and no tax point date of the
/// reported document.
/// </summary>
public sealed class ViDATdd110ReportedTransactionBuilder : TddBuilder<ReportedTransactionType>
{
    private const string ErrorPrefix = "Error in Peppol ViDA pilot TDD 1.1.0 ReportedTransaction builder: ";

    /// <summary>Makes a builder for a TDD of a type and a reporter role.</summary>
    public ViDATdd110ReportedTransactionBuilder(ViDATddTaxDataTypeCode taxDataTypeCode, ViDATddReporterRole reporterRole)
    {
        TaxDataTypeCode = taxDataTypeCode;
        ReporterRole = reporterRole;
    }

    /// <summary>The type of the TDD the transaction is reported by.</summary>
    public ViDATddTaxDataTypeCode TaxDataTypeCode { get; }

    /// <summary>The role of the reporter: a receiver (C3) must also give the VAT total, the total with VAT and the full VAT breakdown.</summary>
    public ViDATddReporterRole ReporterRole { get; }

    /// <summary>The Invoice Transmission UUID (TDT-018) of the transaction, made by the reporter; required.</summary>
    public string? TransmissionUuid { get; set; }

    /// <summary>The customization ID of the reported document.</summary>
    public string? CustomizationId { get; set; }

    /// <summary>The profile ID of the reported document.</summary>
    public string? ProfileId { get; set; }

    /// <summary>The ID (number) of the reported document.</summary>
    public string? Id { get; set; }

    /// <summary>The issue date of the reported document.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>The issue time of the reported document; optional. Written with milliseconds at most, UTC if it has no offset.</summary>
    public XmlOffsetTime? IssueTime { get; set; }

    /// <summary>The type code of the reported document (as <c>380</c>).</summary>
    public string? DocumentTypeCode { get; set; }

    /// <summary>The note of the reported document; optional.</summary>
    public string? Note { get; set; }

    /// <summary>The currency of the reported document.</summary>
    public string? DocumentCurrencyCode { get; set; }

    /// <summary>The tax currency; optional, needs <see cref="TaxTotalTaxCurrency"/>.</summary>
    public string? TaxCurrencyCode { get; set; }

    /// <summary>The start of the invoice period; optional.</summary>
    public DateOnly? InvoicePeriodStart { get; set; }

    /// <summary>The end of the invoice period; optional.</summary>
    public DateOnly? InvoicePeriodEnd { get; set; }

    /// <summary>The description code of the invoice period; optional.</summary>
    public string? InvoicePeriodDescriptionCode { get; set; }

    /// <summary>The references to preceding invoices.</summary>
    public List<BillingReferenceType> BillingReferences { get; } = [];

    /// <summary>The scheme of the endpoint of the seller; optional, not written.</summary>
    public string? SellerEndpointIdSchemeId { get; set; }

    /// <summary>The endpoint of the seller; optional, not written.</summary>
    public string? SellerEndpointId { get; set; }

    /// <summary>The VAT identifier of the seller (BT-31); required unless a VAT breakdown is of the category <c>O</c> (not subject to VAT).</summary>
    public string? SellerTaxId { get; set; }

    /// <summary>The country of the seller; optional.</summary>
    public string? SellerCountryCode { get; set; }

    /// <summary>The VAT identifier of the buyer (BT-48); one of it, <see cref="BuyerCountryCode"/> and <see cref="BuyerName"/> is required.</summary>
    public string? BuyerTaxId { get; set; }

    /// <summary>The country of the buyer (BT-55).</summary>
    public string? BuyerCountryCode { get; set; }

    /// <summary>The registration name of the buyer (BT-44).</summary>
    public string? BuyerName { get; set; }

    /// <summary>The VAT identifier of the seller's tax representative (BT-63); optional.</summary>
    public string? TaxRepresentativeId { get; set; }

    /// <summary>The country of the seller's tax representative (BT-69); optional.</summary>
    public string? TaxRepresentativeCountryCode { get; set; }

    /// <summary>The actual delivery date; optional.</summary>
    public DateOnly? DeliveryDate { get; set; }

    /// <summary>The payment means (taken from the source document, not written into the TDD).</summary>
    public List<PaymentMeansType> PaymentMeans { get; } = [];

    /// <summary>The allowances and charges of the document.</summary>
    public List<AllowanceChargeType> AllowanceCharges { get; } = [];

    /// <summary>The tax total in the document currency.</summary>
    public TaxTotalType? TaxTotalDocumentCurrency { get; set; }

    /// <summary>The tax total in the tax currency; optional, needs <see cref="TaxCurrencyCode"/>.</summary>
    public TaxTotalType? TaxTotalTaxCurrency { get; set; }

    /// <summary>The sum of the net amounts of the lines.</summary>
    public decimal? LineExtensionAmount { get; set; }

    /// <summary>The total without VAT.</summary>
    public decimal? TaxExclusiveTotalAmount { get; set; }

    /// <summary>The total with VAT; required for a receiver (C3).</summary>
    public decimal? TaxInclusiveTotalAmount { get; set; }

    /// <summary>The sum of the allowances; optional.</summary>
    public decimal? AllowanceTotalAmount { get; set; }

    /// <summary>The sum of the charges; optional.</summary>
    public decimal? ChargeTotalAmount { get; set; }

    /// <summary>The paid amount; optional.</summary>
    public decimal? PrepaidAmount { get; set; }

    /// <summary>The rounding amount; optional.</summary>
    public decimal? PayableRoundingAmount { get; set; }

    /// <summary>The amount due.</summary>
    public decimal? PayableAmount { get; set; }

    /// <summary>The lines (at least one).</summary>
    public List<DocumentLineType> DocumentLines { get; } = [];

    /// <summary>
    /// The UUID of a reported document: a UUID of version 5 of <see cref="ViDAInvoiceUuid.Namespace"/> and the text "seller VAT identifier,
    /// type code, ID, issue date (yyyy-MM-dd)", the parts trimmed and separated by one space (as <see cref="ViDAInvoiceUuid.Of(string?, string?, string?, DateOnly?)"/>).
    /// </summary>
    public static Guid ReportedDocumentUuid(string? sellerTaxId, string? documentTypeCode, string? id, DateOnly? issueDate) =>
        ViDAInvoiceUuid.Of(sellerTaxId, documentTypeCode, id, issueDate);

    /// <summary>Sets the issue date and time of the reported document of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public ViDATdd110ReportedTransactionBuilder SetIssueDateTime(DateTimeOffset? dateTime)
    {
        IssueDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        IssueTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>Adds a billing reference built by a <see cref="TddBillingReferenceBuilder"/> (left out when incomplete, which does not stop the build).</summary>
    public ViDATdd110ReportedTransactionBuilder AddBillingReference(Action<TddBillingReferenceBuilder> configure)
    {
        if (BuildPart<TddBillingReferenceBuilder, BillingReferenceType>(new(ViDATdd110Builder.PartProfile), configure, optional: true) is { } reference)
        {
            BillingReferences.Add(reference);
        }

        return this;
    }

    /// <summary>Adds a payment means built by a <see cref="TddPaymentMeansBuilder"/> (left out when incomplete, which does not stop the build).</summary>
    public ViDATdd110ReportedTransactionBuilder AddPaymentMeans(Action<TddPaymentMeansBuilder> configure)
    {
        if (BuildPart<TddPaymentMeansBuilder, PaymentMeansType>(new(ViDATdd110Builder.PartProfile), configure, optional: true) is { } paymentMeans)
        {
            PaymentMeans.Add(paymentMeans);
        }

        return this;
    }

    /// <summary>Adds an allowance or charge built by a <see cref="TddAllowanceChargeBuilder"/> (left out when incomplete, and then this builder fails); needs <see cref="DocumentCurrencyCode"/>.</summary>
    /// <exception cref="InvalidOperationException"><see cref="DocumentCurrencyCode"/> is not set.</exception>
    public ViDATdd110ReportedTransactionBuilder AddAllowanceCharge(Action<TddAllowanceChargeBuilder> configure)
    {
        if (string.IsNullOrEmpty(DocumentCurrencyCode))
        {
            throw new InvalidOperationException("The AllowanceCharge can only be built after the DocumentCurrencyCode is set.");
        }

        if (BuildPart<TddAllowanceChargeBuilder, AllowanceChargeType>(new(ViDATdd110Builder.PartProfile, DocumentCurrencyCode), configure) is { } allowanceCharge)
        {
            AllowanceCharges.Add(allowanceCharge);
        }

        return this;
    }

    /// <summary>Builds <see cref="TaxTotalDocumentCurrency"/> by a <see cref="TddTaxTotalBuilder"/>; needs <see cref="DocumentCurrencyCode"/>.</summary>
    /// <exception cref="InvalidOperationException"><see cref="DocumentCurrencyCode"/> is not set.</exception>
    public ViDATdd110ReportedTransactionBuilder WithTaxTotalDocumentCurrency(Action<TddTaxTotalBuilder> configure)
    {
        var currency = string.IsNullOrEmpty(DocumentCurrencyCode)
            ? throw new InvalidOperationException("The TaxTotal can only be built after the DocumentCurrencyCode is set.")
            : DocumentCurrencyCode;
        TaxTotalDocumentCurrency = BuildPart<TddTaxTotalBuilder, TaxTotalType>(new(ViDATdd110Builder.PartProfile, currency), configure, nameof(TaxTotalDocumentCurrency));
        return this;
    }

    /// <summary>Builds <see cref="TaxTotalTaxCurrency"/> by a <see cref="TddTaxTotalBuilder"/>; needs <see cref="TaxCurrencyCode"/>.</summary>
    /// <exception cref="InvalidOperationException"><see cref="TaxCurrencyCode"/> is not set.</exception>
    public ViDATdd110ReportedTransactionBuilder WithTaxTotalTaxCurrency(Action<TddTaxTotalBuilder> configure)
    {
        var currency = string.IsNullOrEmpty(TaxCurrencyCode)
            ? throw new InvalidOperationException("The TaxTotal can only be built after the TaxCurrencyCode is set.")
            : TaxCurrencyCode;
        TaxTotalTaxCurrency = BuildPart<TddTaxTotalBuilder, TaxTotalType>(new(ViDATdd110Builder.PartProfile, currency), configure, nameof(TaxTotalTaxCurrency));
        return this;
    }

    /// <summary>Adds a line built by a <see cref="ViDATdd110DocumentLineBuilder"/> (left out when incomplete, and then this builder fails); needs <see cref="DocumentCurrencyCode"/>.</summary>
    /// <exception cref="InvalidOperationException"><see cref="DocumentCurrencyCode"/> is not set.</exception>
    public ViDATdd110ReportedTransactionBuilder AddDocumentLine(Action<ViDATdd110DocumentLineBuilder> configure)
    {
        if (string.IsNullOrEmpty(DocumentCurrencyCode))
        {
            throw new InvalidOperationException("The DocumentLine can only be built after the DocumentCurrencyCode is set.");
        }

        if (BuildPart<ViDATdd110DocumentLineBuilder, DocumentLineType>(new(DocumentCurrencyCode), configure) is { } line)
        {
            DocumentLines.Add(line);
        }

        return this;
    }

    // A source document without a currency gets no tax totals and lines: Check then logs the missing DocumentCurrencyCode.
    private bool HasDocumentCurrency => !string.IsNullOrEmpty(DocumentCurrencyCode);

    /// <summary>Takes every field of an invoice: header, parties, payment means, allowances and charges, tax totals, monetary totals and lines.</summary>
    public ViDATdd110ReportedTransactionBuilder InitFromInvoice(InvoiceType invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        InitFrom(new TddSourceFields(invoice));
        foreach (var line in invoice.InvoiceLine.Where(_ => HasDocumentCurrency))
        {
            AddDocumentLine(l => l.InitFromInvoiceLine(line));
        }

        return this;
    }

    /// <summary>Takes every field of a credit note, as <see cref="InitFromInvoice"/> of an invoice.</summary>
    public ViDATdd110ReportedTransactionBuilder InitFromCreditNote(CreditNoteType creditNote)
    {
        ArgumentNullException.ThrowIfNull(creditNote);
        InitFrom(new TddSourceFields(creditNote));
        foreach (var line in creditNote.CreditNoteLine.Where(_ => HasDocumentCurrency))
        {
            AddDocumentLine(l => l.InitFromCreditNoteLine(line));
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var ok = TddBuilderChecks.Required(log, ErrorPrefix, "Invoice Transmission UUID (TDT-018)", TransmissionUuid);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "CustomizationID", CustomizationId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ProfileID", ProfileId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ID", Id);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueDate", IssueDate);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentTypeCode", DocumentTypeCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentCurrencyCode", DocumentCurrencyCode);
        if (string.IsNullOrEmpty(SellerTaxId) && !IsNotSubjectToVat())
        {
            log.Error(ErrorPrefix + "Seller VAT identifier (BT-31) is missing");
            ok = false;
        }

        if (string.IsNullOrEmpty(BuyerTaxId) && string.IsNullOrEmpty(BuyerCountryCode) && string.IsNullOrEmpty(BuyerName))
        {
            log.Error(ErrorPrefix + "The BUYER (BG-07) needs at least one of BuyerTaxID (BT-48), BuyerCountryCode (BT-55) or BuyerName (BT-44)");
            ok = false;
        }

        if (TaxTotalDocumentCurrency is null || TaxTotalDocumentCurrency.TaxSubtotal.Count == 0)
        {
            log.Error(ErrorPrefix + "TaxTotalDocumentCurrency with at least one VAT breakdown (BG-23) is missing");
            ok = false;
        }

        if (TaxTotalTaxCurrency is not null && string.IsNullOrEmpty(TaxCurrencyCode))
        {
            log.Error(ErrorPrefix + "If TaxTotalAmountTaxCurrency is provided, TaxCurrencyCode must also be provided");
            ok = false;
        }
        else if (TaxTotalTaxCurrency is null && !string.IsNullOrEmpty(TaxCurrencyCode))
        {
            log.Error(ErrorPrefix + "If TaxCurrencyCode is provided, TaxTotalAmountTaxCurrency must also be provided");
            ok = false;
        }

        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "LineExtensionAmount", LineExtensionAmount);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "TaxExclusiveTotalAmount", TaxExclusiveTotalAmount);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "PayableAmount", PayableAmount);
        if (DocumentLines.Count == 0)
        {
            log.Error(ErrorPrefix + "At least one DocumentLine is needed");
            ok = false;
        }

        if (ReporterRole == ViDATddReporterRole.Receiver)
        {
            ok &= CheckBuySideFields(log);
        }

        return ok;
    }

    /// <inheritdoc/>
    protected override ReportedTransactionType Create()
    {
        var currency = DocumentCurrencyCode;
        var document = new ReportedDocumentType
        {
            ID = new IDType(Id!),
            UUID = new UUIDType(ReportedDocumentUuid(SellerTaxId, DocumentTypeCode, Id, IssueDate).ToString()),
            IssueDate = new IssueDateType(IssueDate!.Value),
            DocumentTypeCode = DocumentTypeCode,
            DocumentCurrencyCode = new DocumentCurrencyCodeType(currency!),
            InvoicePeriod = TddUblParts.Of(InvoicePeriodStart, InvoicePeriodEnd, InvoicePeriodDescriptionCode),
            BillingReference = [.. BillingReferences],
            AllowanceCharge = [.. AllowanceCharges],
            DocumentLine = [.. DocumentLines],
        };
        if (!string.IsNullOrEmpty(CustomizationId))
        {
            document.CustomizationID = new CustomizationIDType(CustomizationId);
        }

        if (!string.IsNullOrEmpty(ProfileId))
        {
            document.ProfileID = new ProfileIDType(ProfileId);
        }

        if (TddBuilderChecks.WithMillisAndOffset(IssueTime) is { } issueTime)
        {
            document.IssueTime = new IssueTimeType(issueTime);
        }

        if (!string.IsNullOrEmpty(Note))
        {
            document.Note = new NoteType(Note);
        }

        if (!string.IsNullOrEmpty(TaxCurrencyCode))
        {
            document.TaxCurrencyCode = new TaxCurrencyCodeType(TaxCurrencyCode);
        }

        var seller = new PartyType();
        if (!string.IsNullOrEmpty(SellerTaxId))
        {
            seller.PartyTaxScheme.Add(TddUblParts.VatScheme(SellerTaxId));
        }

        if (!string.IsNullOrEmpty(SellerCountryCode))
        {
            seller.PostalAddress = TddUblParts.CountryAddress(SellerCountryCode);
        }

        document.AccountingSupplierParty = new SupplierPartyType { Party = seller };

        var buyer = new PartyType();
        if (!string.IsNullOrEmpty(BuyerCountryCode))
        {
            buyer.PostalAddress = TddUblParts.CountryAddress(BuyerCountryCode);
        }

        if (!string.IsNullOrEmpty(BuyerTaxId))
        {
            buyer.PartyTaxScheme.Add(TddUblParts.VatScheme(BuyerTaxId));
        }

        if (!string.IsNullOrEmpty(BuyerName))
        {
            buyer.PartyLegalEntity.Add(new PartyLegalEntityType { RegistrationName = new RegistrationNameType(BuyerName) });
        }

        document.AccountingCustomerParty = new CustomerPartyType { Party = buyer };

        if (!string.IsNullOrEmpty(TaxRepresentativeId) || !string.IsNullOrEmpty(TaxRepresentativeCountryCode))
        {
            var representative = new PartyType();
            if (!string.IsNullOrEmpty(TaxRepresentativeCountryCode))
            {
                representative.PostalAddress = TddUblParts.CountryAddress(TaxRepresentativeCountryCode);
            }

            if (!string.IsNullOrEmpty(TaxRepresentativeId))
            {
                representative.PartyTaxScheme.Add(TddUblParts.VatScheme(TaxRepresentativeId));
            }

            document.TaxRepresentativeParty = representative;
        }

        if (DeliveryDate is { } deliveryDate)
        {
            document.Delivery = new DeliveryType { ActualDeliveryDate = new ActualDeliveryDateType(deliveryDate) };
        }

        document.TaxTotal.Add(TaxTotalDocumentCurrency!);
        if (TaxTotalTaxCurrency is not null)
        {
            document.TaxTotal.Add(TaxTotalTaxCurrency);
        }

        document.MonetaryTotal = new MonetaryTotalType
        {
            LineExtensionAmount = new LineExtensionAmountType(LineExtensionAmount!.Value) { CurrencyID = currency },
            TaxExclusiveAmount = new TaxExclusiveAmountType(TaxExclusiveTotalAmount!.Value) { CurrencyID = currency },
            TaxInclusiveAmount = TaxInclusiveTotalAmount is { } inclusive ? new TaxInclusiveAmountType(inclusive) { CurrencyID = currency } : null,
            AllowanceTotalAmount = AllowanceTotalAmount is { } allowances ? new AllowanceTotalAmountType(allowances) { CurrencyID = currency } : null,
            ChargeTotalAmount = ChargeTotalAmount is { } charges ? new ChargeTotalAmountType(charges) { CurrencyID = currency } : null,
            PrepaidAmount = PrepaidAmount is { } prepaid ? new PrepaidAmountType(prepaid) { CurrencyID = currency } : null,
            PayableRoundingAmount = PayableRoundingAmount is { } rounding ? new PayableRoundingAmountType(rounding) { CurrencyID = currency } : null,
            PayableAmount = new PayableAmountType(PayableAmount!.Value) { CurrencyID = currency },
        };
        return new ReportedTransactionType { TransmissionUUID = TransmissionUuid, ReportedDocument = document };
    }

    private bool IsNotSubjectToVat() =>
        TaxTotalDocumentCurrency?.TaxSubtotal.Any(s => s.TaxCategory?.ID?.Value == "O") == true;

    private bool CheckBuySideFields(TddBuildLog log)
    {
        var ok = true;
        if (TaxTotalDocumentCurrency?.TaxAmount is null)
        {
            log.Error(ErrorPrefix + "Invoice total VAT amount (BT-110) is missing - it is mandatory for the Reporter role 'C3'");
            ok = false;
        }

        if (TaxInclusiveTotalAmount is null)
        {
            log.Error(ErrorPrefix + "Invoice total amount with VAT (BT-112) is missing - it is mandatory for the Reporter role 'C3'");
            ok = false;
        }

        // As phax and the rule ibr-tdd-92 of the ViDA TDD 1.1.0: for C3 every VAT breakdown has its rate, category O included.
        var index = 0;
        foreach (var subtotal in TaxTotalDocumentCurrency?.TaxSubtotal ?? [])
        {
            if (subtotal.TaxAmount is null || subtotal.TaxCategory?.ID is null || subtotal.TaxCategory.Percent is null)
            {
                log.Error(ErrorPrefix + $"The VAT breakdown (BG-23) at index {index} must contain the VAT category tax amount (BT-117), the VAT category code (BT-118) and the VAT category rate (BT-119) for the Reporter role 'C3'");
                ok = false;
            }

            index++;
        }

        return ok;
    }

    private void InitFrom(TddSourceFields source)
    {
        CustomizationId = source.CustomizationId;
        ProfileId = source.ProfileId;
        Id = source.Id;
        IssueDate = source.IssueDate;
        IssueTime = source.IssueTime;
        DocumentTypeCode = source.TypeCode;
        Note = source.Note;
        DocumentCurrencyCode = source.DocumentCurrencyCode;
        // A tax currency equal to the document currency is no tax currency: its tax total is the one of the document currency.
        TaxCurrencyCode = source.TaxCurrencyCode == source.DocumentCurrencyCode ? null : source.TaxCurrencyCode;
        if (source.InvoicePeriod is { } period)
        {
            InvoicePeriodStart = period.StartDate?.Value.Date;
            InvoicePeriodEnd = period.EndDate?.Value.Date;
            if (period.DescriptionCode.Count > 0)
            {
                InvoicePeriodDescriptionCode = period.DescriptionCode[0].Value;
            }
        }

        foreach (var billingReference in source.BillingReferences)
        {
            AddBillingReference(b => b.InitFromUbl(billingReference));
        }

        if (source.Seller is { } seller)
        {
            if (seller.EndpointID is { } endpoint)
            {
                SellerEndpointIdSchemeId = endpoint.SchemeID;
                SellerEndpointId = endpoint.Value;
            }

            SellerTaxId = TddUblParts.VatCompanyId(seller);
            SellerCountryCode = seller.PostalAddress?.Country?.IdentificationCode?.Value;
        }

        if (source.Buyer is { } buyer)
        {
            BuyerTaxId = TddUblParts.VatCompanyId(buyer);
            BuyerCountryCode = buyer.PostalAddress?.Country?.IdentificationCode?.Value;
            if (buyer.PartyLegalEntity.Count > 0)
            {
                BuyerName = buyer.PartyLegalEntity[0].RegistrationName?.Value;
            }
        }

        if (source.TaxRepresentative is { } representative)
        {
            TaxRepresentativeId = TddUblParts.VatCompanyId(representative);
            TaxRepresentativeCountryCode = representative.PostalAddress?.Country?.IdentificationCode?.Value;
        }

        DeliveryDate = source.ActualDeliveryDate;
        foreach (var paymentMeans in source.PaymentMeans)
        {
            AddPaymentMeans(p => p.InitFromUbl(paymentMeans));
        }

        foreach (var allowanceCharge in source.AllowanceCharges.Where(_ => HasDocumentCurrency))
        {
            AddAllowanceCharge(a => a.InitFromUbl(allowanceCharge));
        }

        if (!string.IsNullOrEmpty(DocumentCurrencyCode) && source.TaxTotalOf(DocumentCurrencyCode) is { } documentTaxTotal)
        {
            WithTaxTotalDocumentCurrency(t => t.InitFromUbl(documentTaxTotal));
        }

        if (!string.IsNullOrEmpty(TaxCurrencyCode) && source.TaxTotalOf(TaxCurrencyCode) is { } taxTaxTotal)
        {
            WithTaxTotalTaxCurrency(t => t.InitFromUbl(taxTaxTotal));
        }

        if (source.LegalMonetaryTotal is { } total)
        {
            LineExtensionAmount = total.LineExtensionAmount?.Value;
            TaxExclusiveTotalAmount = total.TaxExclusiveAmount?.Value;
            TaxInclusiveTotalAmount = total.TaxInclusiveAmount?.Value;
            AllowanceTotalAmount = total.AllowanceTotalAmount?.Value;
            ChargeTotalAmount = total.ChargeTotalAmount?.Value;
            PrepaidAmount = total.PrepaidAmount?.Value;
            PayableRoundingAmount = total.PayableRoundingAmount?.Value;
            PayableAmount = total.PayableAmount?.Value;
        }
    }
}
