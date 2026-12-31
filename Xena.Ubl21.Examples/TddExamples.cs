using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.CommonExtensionComponents;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Uae;
using Xena.Ubl21.Tdd.Vida;
using UaeTaxData = Xena.Ubl21.Tdd.Uae.V10;

namespace Xena.Ubl21.Examples;

/// <summary>The examples of the README for the Peppol Tax Data Documents.</summary>
public static class TddExamples
{
    /// <summary>A ViDA TDD 1.1.0 example copied next to the program.</summary>
    public static string ExampleViDATdd => Path.Combine(AppContext.BaseDirectory, "ViDA-TDD-1.1.0-Example.xml");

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

    private static PartyType Party(string vatNumber, string legalName)
    {
        var party = new PartyType();
        party.PartyTaxScheme.Add(new PartyTaxSchemeType { CompanyID = vatNumber, TaxScheme = new TaxSchemeType { ID = "VAT" } });
        party.PartyLegalEntity.Add(new PartyLegalEntityType { RegistrationName = legalName });
        return party;
    }
}
