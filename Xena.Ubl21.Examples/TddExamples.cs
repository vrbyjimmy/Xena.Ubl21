using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.CommonExtensionComponents;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Sk;
using Xena.Ubl21.Tdd.Sk.Builders;
using Xena.Ubl21.Tdd.Uae;
using Xena.Ubl21.Tdd.Uae.Builders;
using Xena.Ubl21.Tdd.Vida;
using Xena.Ubl21.Tdd.Vida.Builders;
using UaeTaxData = Xena.Ubl21.Tdd.Uae.V10;

namespace Xena.Ubl21.Examples;

/// <summary>The examples of the README for the Peppol Tax Data Documents.</summary>
public static class TddExamples
{
    /// <summary>A ViDA TDD 1.1.0 example copied next to the program.</summary>
    public static string ExampleViDATdd => Path.Combine(AppContext.BaseDirectory, "ViDA-TDD-1.1.0-Example.xml");

    /// <summary>An invoice of the OpenPeppol ViDA pilot testing (Peppol BIS Billing 3.0), copied next to the program.</summary>
    public static string ExampleViDASourceInvoice => Path.Combine(AppContext.BaseDirectory, "ViDA-Source-Invoice.xml");

    /// <summary>A Slovak invoice (Peppol BIS Billing 3.0), copied next to the program.</summary>
    public static string ExampleSkSourceInvoice => Path.Combine(AppContext.BaseDirectory, "SK-Source-Invoice.xml");

    /// <summary>A UAE tax invoice (PINT AE), copied next to the program.</summary>
    public static string ExampleUaeSourceInvoice => Path.Combine(AppContext.BaseDirectory, "UAE-Source-Invoice.xml");

    /// <summary>Reads a ViDA TDD and returns what it reports.</summary>
    public static string ReadViDATdd(string path)
    {
        var tdd = ViDATdd110Marshaller.TaxData().Read(path);
        var role = ViDATddCodes.ReporterRoleOf(tdd.ReporterRole?.Value);
        var document = tdd.ReportedTransaction[0].ReportedDocument!;
        return $"TDD {tdd.UUID!.Value} by the {role}: document {document.ID!.Value} of {document.IssueDate!.Value}, {document.DocumentLine.Count} lines";
    }

    /// <summary>Validates a ViDA TDD by the XML schema and the Schematron rules in force today.</summary>
    public static string ValidateViDATdd(string path)
    {
        TddRuleSet rules = ViDATddRules.InForce();
        TddValidationResult result = rules.Validate(path);
        foreach (var error in result.SchemaErrors)
        {
            Console.WriteLine(error);
        }

        foreach (var failure in result.Failures)
        {
            Console.WriteLine($"{failure.Id} {failure.Severity} {failure.Location}: {failure.Text}");
        }

        return $"{rules.Id}: {(result.IsValid ? "valid" : "not valid")}";
    }

    /// <summary>Makes a UAE TDD of an invoice in code, validates it by the current rules and writes it.</summary>
    /// <param name="sourceInvoice">The file of the reported invoice, carried in the TDD as its source document.</param>
    public static string CreateUaeTdd(string sourceInvoice)
    {
        var tdd = new UaeTaxData.TaxDataType
        {
            CustomizationID = "urn:peppol:taxdata:ae-1",
            ProfileID = "urn:peppol:taxreporting",
            IssueDate = new IssueDateType(new DateOnly(2026, 12, 31)),
            IssueTime = new IssueTimeType(new XmlOffsetTime(new TimeOnly(12, 0), TimeSpan.Zero)),
            DocumentTypeCode = UaeTddDocumentTypeCode.Submit.Code(),
            DocumentScope = UaeTddDocumentScope.Domestic.Code(),
            ReporterRole = UaeTddReporterRole.Sender.Code(),
            ReportingParty = new PartyType { EndpointID = new EndpointIDType("dummy-sender") { SchemeID = "0235" } },
            ReceivingParty = new PartyType { EndpointID = new EndpointIDType("dummy-receiver") { SchemeID = "0242" } },
            ReportersRepresentative = new PartyType(),
        };
        tdd.ReportersRepresentative.PartyIdentification.Add(new PartyIdentificationType { ID = new IDType("dummy-representative") { SchemeID = "0242" } });

        var document = new UaeTaxData.ReportedDocumentType
        {
            CustomizationID = "urn:peppol:pint:billing-1@ae-1",
            ProfileID = "urn:peppol:bis:billing",
            ID = "inv1",
            UUID = "eca87285-6b30-4691-b4b7-f97da43c1760",
            IssueDate = new IssueDateType(new DateOnly(2026, 12, 30)),
            IssueTime = new IssueTimeType(new TimeOnly(12, 34, 56)),
            DocumentTypeCode = "380",
            DocumentCurrencyCode = "AED",
            AccountingSupplierParty = new SupplierPartyType { Party = Party("123456789", "Seller Legal Name") },
            AccountingCustomerParty = new CustomerPartyType { Party = Party("9876543210000", "Buyer Legal Name") },
        };
        document.TaxTotal.Add(new TaxTotalType { TaxAmount = new TaxAmountType(2.3m) { CurrencyID = "AED" } });
        document.MonetaryTotal.Add(new UaeTaxData.MonetaryTotalType { TaxExclusiveAmount = new TaxExclusiveAmountType(282.9m) { CurrencyID = "AED" } });
        var source = new System.Xml.XmlDocument();
        source.Load(sourceInvoice);
        tdd.ReportedTransaction.Add(new UaeTaxData.ReportedTransactionType
        {
            TransportHeaderID = "cf510157-2967-460b-806a-a6e63b052164",
            ReportedDocument = document,
            SourceDocument = new UBLExtensionType { ExtensionContent = new ExtensionContentType { Any = source.DocumentElement } },
        });

        var result = UaeTddRules.InForce(new DateOnly(2026, 12, 31)).Validate(tdd);
        if (!result.IsValid)
        {
            throw new InvalidOperationException(result + ": " + string.Join("; ", result.Errors.Select(e => e.Id + " " + e.Text)));
        }

        return UaeTdd10Marshaller.TaxData().WriteToString(tdd);
    }

    /// <summary>
    /// Builds the ViDA TDD 1.1.0 that the receiver's access point (C3) reports of a received invoice, validates it by the rules 1.1.0 and
    /// returns the UUID of the reported document (made of the seller's VAT identifier, the type, the number and the date).
    /// </summary>
    public static string BuildViDATdd(string sourceInvoice)
    {
        var invoice = Ubl21Marshaller.Invoice().Read(sourceInvoice);
        var tdd = new ViDATdd110Builder
        {
            TaxDataTypeCode = ViDATddTaxDataTypeCode.Submit,
            DocumentScope = ViDATddDocumentScope.IntraCommunity,
            ReporterRole = ViDATddReporterRole.Receiver,
            TaxAuthorityId = "DK",
            ReportingParty = PeppolParticipantId.WithDefaultScheme("9913:dk12345674"),
            ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:tax-dk"),
            ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:my-access-point"),
        }.WithReportedTransaction(t =>
        {
            t.InitFromInvoice(invoice);
            t.TransmissionUuid = "61fa4ea4-7d1e-42de-8c28-4ff6ffff1e73";  // the UUID of the transmission of the invoice
        }).BuildOrThrow();   // throws a TddBuildException with the messages when a required field is missing

        var result = ViDATddRules.V110.Validate(tdd);
        var document = tdd.ReportedTransaction[0].ReportedDocument!;
        return $"{(result.IsValid ? "valid" : "not valid")} ViDA TDD of {document.ID!.Value}, UUID {document.UUID!.Value}";
    }

    /// <summary>Builds the Slovak TDD 1.1.0 of a sent invoice, validates it by the rules 1.1.0 and returns it as XML.</summary>
    public static string BuildSkTdd(string sourceInvoice)
    {
        var invoice = Ubl21Marshaller.Invoice().Read(sourceInvoice);
        var log = new TddBuildLog(message => Console.WriteLine(message.Text));  // every missing or invalid field, as it is found
        var builder = new SkTdd110Builder
        {
            Log = log,
            TaxDataTypeCode = SkTddTaxDataTypeCode.Submit,
            DocumentScope = SkTddDocumentScope.Domestic,
            ReporterRole = SkTddReporterRole.Sender,
            TaxAuthorityId = "SK",
            ReportingParty = PeppolParticipantId.WithDefaultScheme("0245:2020000001"),
            ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:tax-sk"),
            ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:my-access-point"),
        }.WithReportedTransaction(t => t.InitFromInvoice(invoice));
        var tdd = builder.Build() ?? throw new InvalidOperationException(string.Join("; ", log.Errors.Select(e => e.Text)));

        var result = SkTddRules.V110.Validate(tdd);
        if (!result.IsValid)
        {
            throw new InvalidOperationException(result + ": " + string.Join("; ", result.Errors.Select(e => e.Id + " " + e.Text)));
        }

        return SkTdd10Marshaller.TaxData().WriteToString(tdd);
    }

    /// <summary>
    /// Builds the UAE TDD of a sent invoice (the invoice itself carried as its source document, without embedded attachments) and returns
    /// what the current rules say of it.
    /// </summary>
    public static string BuildUaeTdd(string sourceInvoice)
    {
        var invoice = Ubl21Marshaller.Invoice().Read(sourceInvoice);
        var tdd = new UaeTdd10Builder
        {
            DocumentTypeCode = UaeTddDocumentTypeCode.Submit,
            DocumentScope = UaeTddDocumentScope.Domestic,
            ReporterRole = UaeTddReporterRole.Sender,
            ReportingParty = PeppolParticipantId.WithDefaultScheme("0235:1234567890"),
            ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:tax-ae"),
            ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:my-access-point"),
        }.WithReportedTransaction(t =>
        {
            t.TransportHeaderId = "cf510157-2967-460b-806a-a6e63b052164";  // the UUID of the SBDH the invoice was sent in
            t.InitFromInvoice(invoice);
        }).BuildOrThrow();

        var rules = UaeTddRules.InForce();
        return $"{rules.Id}: {(rules.Validate(tdd).IsValid ? "valid" : "not valid")}";
    }

    private static PartyType Party(string vatNumber, string legalName)
    {
        var party = new PartyType();
        party.PartyTaxScheme.Add(new PartyTaxSchemeType { CompanyID = vatNumber, TaxScheme = new TaxSchemeType { ID = "VAT" } });
        party.PartyLegalEntity.Add(new PartyLegalEntityType { RegistrationName = legalName });
        return party;
    }
}
