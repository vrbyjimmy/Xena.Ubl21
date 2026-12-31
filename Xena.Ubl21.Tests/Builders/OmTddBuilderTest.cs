using System.Xml;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Documents;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Om;
using Xena.Ubl21.Tdd.Om.Builders;
using Xena.Ubl21.Tdd.Om.V10;

namespace Xena.Ubl21.Tests.Builders;

/// <summary>The builders and the invoice UUID of the Oman TDD 1.0 (as the tests of phax peppol-om): every TDD they make is valid by the rules.</summary>
[TestClass]
public sealed class OmTddBuilderTest
{
    // phax validates the TDDs made by hand by the rules 1.0.1: those of 1.0.2 also compare the reported document with the source document
    private static readonly TddRuleSet Rules = OmTddRules.V101;

    [TestMethod]
    public void InvoiceUuidOfTheSolutionArchitecture()
    {
        Assert.AreEqual("0248 5060012349998 380 33445566 2026-01-13 100.00 105.00",
            OmInvoiceUuid.Input("0248", "5060012349998", "380", "33445566", new DateOnly(2026, 1, 13), 100.00m, 105.00m, null));
        Assert.AreEqual(new Guid("7b95376b-e63c-50e0-a0e9-62f2092288a6"),
            OmInvoiceUuid.Of(" 0248\t", "\n5060012349998 ", "380", "33445566\r\n", new DateOnly(2026, 1, 13), 100.00m, 105.00m, null));
    }

    [TestMethod]
    public void InvoiceUuidOfProfitMargin()
    {
        Assert.AreEqual("0248 5060012349998 380 33445566 2026-01-13 1032.210",
            OmInvoiceUuid.Input("0248", "5060012349998", "380", "33445566", new DateOnly(2026, 1, 13), 100.00m, 105.00m, " 1032.210 "));
        Assert.AreEqual("0248 5060012349998 380 33445566 2026-01-13 1032.210",
            OmInvoiceUuid.Input("0248", "5060012349998", "380", "33445566", new DateOnly(2026, 1, 13), null, null, "1032.210"));
        Assert.AreEqual(new Guid("b6635675-3369-5b3e-9628-5edf2c7796eb"),
            OmInvoiceUuid.Of("0248", "5060012349998", "380", "33999999", new DateOnly(2026, 12, 1), null, null, "105.00"));
        Assert.ThrowsExactly<ArgumentNullException>(() => OmInvoiceUuid.Input("0248", "1", "380", "1", new DateOnly(2026, 1, 1), null, 1m, null));
        Assert.ThrowsExactly<ArgumentException>(() => OmInvoiceUuid.Input(" ", "1", "380", "1", new DateOnly(2026, 1, 1), 1m, 1m, null));
    }

    [TestMethod]
    public void InvoiceUuidOfInvoice()
    {
        var invoice = new InvoiceType
        {
            ID = new IDType("33445566"),
            IssueDate = new IssueDateType(new DateOnly(2026, 1, 13)),
            InvoiceTypeCode = new InvoiceTypeCodeType("380"),
            DocumentCurrencyCode = new DocumentCurrencyCodeType("OMR"),
            AccountingSupplierParty = new SupplierPartyType
            {
                Party = new PartyType { EndpointID = new EndpointIDType("5060012349998") { SchemeID = "0248" } },
            },
        };
        Assert.IsNull(OmInvoiceUuid.Of(invoice));
        invoice.TaxTotal.Add(new TaxTotalType { TaxAmount = new TaxAmountType(100.00m) { CurrencyID = "OMR" } });
        invoice.LegalMonetaryTotal = new CommonAggregateComponents.MonetaryTotalType { TaxInclusiveAmount = new TaxInclusiveAmountType(105.00m) { CurrencyID = "OMR" } };
        var uuid = OmInvoiceUuid.Of(invoice);
        Assert.AreEqual(new Guid("7b95376b-e63c-50e0-a0e9-62f2092288a6"), uuid);
        Assert.AreEqual(uuid.ToString(), new OmTdd10ReportedTransactionBuilder().InitFromInvoice(invoice).Uuid);

        invoice.AdditionalDocumentReference.Add(new DocumentReferenceType
        {
            ID = new IDType("pm"),
            DocumentTypeCode = new DocumentTypeCodeType(OmInvoiceUuid.DocumentTypeCodePmTotal),
            DocumentDescription = [new DocumentDescriptionType("1032.210")],
        });
        var profitMargin = OmInvoiceUuid.Of("0248", "5060012349998", "380", "33445566", new DateOnly(2026, 1, 13), null, null, "1032.210");
        Assert.AreEqual(profitMargin, OmInvoiceUuid.Of(invoice));
        invoice.TaxTotal.Clear();
        invoice.LegalMonetaryTotal = null;
        Assert.AreEqual(profitMargin, OmInvoiceUuid.Of(invoice));

        invoice.UUID = new UUIDType("a6bdaeb8-ce06-46ea-8e53-805cc05f3dba");
        Assert.AreEqual("a6bdaeb8-ce06-46ea-8e53-805cc05f3dba", new OmTdd10ReportedTransactionBuilder().InitFromInvoice(invoice).Uuid);
    }

    [TestMethod]
    public void InitCopiesPartyNames()
    {
        var invoice = new InvoiceType
        {
            AccountingSupplierParty = new SupplierPartyType { Party = Named("Seller name") },
            AccountingCustomerParty = new CustomerPartyType { Party = Named("Buyer name") },
        };
        var fromInvoice = new OmTdd10ReportedTransactionBuilder().InitFromInvoice(invoice);
        Assert.AreEqual("Seller name", fromInvoice.SellerName);
        Assert.AreEqual("Buyer name", fromInvoice.BuyerName);

        var creditNote = new CreditNoteType
        {
            AccountingSupplierParty = new SupplierPartyType { Party = Named("Seller name") },
            AccountingCustomerParty = new CustomerPartyType { Party = Named("Buyer name") },
        };
        var fromCreditNote = new OmTdd10ReportedTransactionBuilder().InitFromCreditNote(creditNote);
        Assert.AreEqual("Seller name", fromCreditNote.SellerName);
        Assert.AreEqual("Buyer name", fromCreditNote.BuyerName);
    }

    [TestMethod]
    public void BasicMinimal()
    {
        var tdd = Header().WithReportedTransaction(t => Minimal(t)).BuildOrThrow();
        var document = tdd.ReportedTransaction[0].ReportedDocument!;
        Assert.AreEqual("Seller name", document.AccountingSupplierParty!.Party!.PartyLegalEntity[0].RegistrationName!.Value);
        Assert.AreEqual("Buyer name", document.AccountingCustomerParty!.Party!.PartyLegalEntity[0].RegistrationName!.Value);
        Assert.AreEqual(new DateOnly(2026, 4, 29), tdd.ReportedTransaction[0].IssueDate!.Value.Date);
        AssertValid(tdd);
    }

    [TestMethod]
    public void BasicMaximal()
    {
        var tdd = Header().WithReportedTransaction(t =>
        {
            Minimal(t);
            t.IssueTime = new XmlOffsetTime(new TimeOnly(20, 8), TimeSpan.Zero);
            t.TaxCurrencyCode = "EUR";
            t.TaxTotalAmountTaxCurrency = 500m;
            t.AddCustomContent(new OmTdd10CustomContent("ID1", "val1"));
        }).BuildOrThrow();
        Assert.HasCount(2, tdd.ReportedTransaction[0].ReportedDocument!.TaxTotal);
        AssertValid(tdd);
    }

    [TestMethod]
    public void FromInvoice()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(AppContext.BaseDirectory, "Resources", "tdd", "uae", "phax", "billing", "inv", "Standard tax invoice.xml"));

        // an invoice of Oman carries the UUID of version 5 the rules 1.0.2 check
        invoice.UUID = new UUIDType(OmInvoiceUuid.Of(invoice)!.Value.ToString());
        var tdd = Header().WithReportedTransaction(t =>
        {
            t.SetReceivedDateTime(new DateTimeOffset(2026, 4, 29, 9, 0, 0, TimeSpan.FromHours(4)));
            t.InitFromInvoice(invoice);
        }).BuildOrThrow();
        var document = tdd.ReportedTransaction[0].ReportedDocument!;
        Assert.AreEqual(invoice.UUID!.Value, document.UUID!.Value);
        Assert.AreEqual("VAT", document.AccountingCustomerParty!.Party!.PartyTaxScheme[0].TaxScheme!.ID!.Value);
        Assert.AreEqual(invoice.ID!.Value, document.ID!.Value);
        Assert.AreEqual("Invoice", tdd.ReportedTransaction[0].SourceDocument!.ExtensionContent!.Any!.LocalName);
        AssertValid(tdd, OmTddRules.V102);
    }

    [TestMethod]
    public void IsEveryRequiredFieldSetLog()
    {
        var builder = new OmTdd10Builder();
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        Assert.IsNotEmpty(log.Messages);
        Assert.AreEqual(log.Messages.Count, log.Errors.Count());
        StringAssert.Contains(log.Messages[0].Text, "is missing");
        StringAssert.StartsWith(log.Messages[0].Text, "Error in Peppol OM TDD 1.0 builder: ");
    }

    [TestMethod]
    public void LogListener()
    {
        var errors = new List<string>();
        var builder = new OmTdd10Builder { Log = new TddBuildLog(m => errors.Add(m.Text)) };
        Assert.IsNull(builder.Build());
        Assert.IsNotEmpty(errors);
        errors.Clear();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet());
        Assert.IsEmpty(errors);
        builder.WithReportedTransaction(t =>
        {
            Assert.IsNull(t.Build());
            Assert.IsNotEmpty(errors);
        });
    }

    [TestMethod]
    public void RandomUuid()
    {
        var builder = new OmTdd10Builder().SetRandomUuid();
        Assert.AreEqual(4, Guid.Parse(builder.Uuid!).Version);
    }

    private static PartyType Named(string name) => new() { PartyLegalEntity = [new PartyLegalEntityType { RegistrationName = new RegistrationNameType(name) }] };

    private static OmTdd10Builder Header() => new OmTdd10Builder
    {
        DocumentTypeCode = OmTddDocumentTypeCode.Submit,
        DocumentScope = OmTddDocumentScope.Domestic,
        ReporterRole = OmTddReporterRole.Sender,
        ReportingParty = PeppolParticipantId.WithDefaultScheme("0235:c1id"),
        ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:c5id"),
        ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
    }.SetRandomUuid();

    private static OmTdd10ReportedTransactionBuilder Minimal(OmTdd10ReportedTransactionBuilder t)
    {
        t.TransportHeaderId = "my-sbdh-uuid-12345678";
        t.ReceivedDate = new DateOnly(2026, 4, 29);
        t.ReceivedTime = new XmlOffsetTime(new TimeOnly(9, 0), TimeSpan.Zero);
        t.CustomizationId = "urn:peppol:pint:billing-1@om-1";
        t.ProfileId = "urn:peppol:bis:billing";
        t.Id = "invoice-1";
        t.Uuid = "02de16f6-2395-59ba-89c4-6de86caf661a";
        t.IssueDate = new DateOnly(2026, 4, 28);
        t.DocumentTypeCode = "380";
        t.DocumentCurrencyCode = "OMR";
        t.SellerName = "Seller name";
        t.SellerTaxId = "123456789";
        t.SellerTaxSchemeId = "VAT";
        t.BuyerName = "Buyer name";
        t.BuyerId = "11223344";
        t.BuyerIdSchemeId = "OM:TIN";
        t.BuyerTaxId = "987654321";
        t.TaxTotalAmountDocumentCurrency = 123.45m;
        t.TaxExclusiveTotalAmount = 1200m;
        var xml = new XmlDocument();
        xml.LoadXml("<Invoice xmlns='urn:oasis:names:specification:ubl:schema:xsd:Invoice-2'>\n... omitted for brevity ...\n</Invoice>");
        t.SourceDocument = xml.DocumentElement;
        return t;
    }

    [TestMethod]
    public void NewBuilderHasUuid() => Assert.IsTrue(Guid.TryParse(new OmTdd10Builder().Uuid, out _));

    private static void AssertValid(TaxDataType tdd, TddRuleSet? rules = null)
    {
        var result = (rules ?? Rules).ValidateString(OmTdd10Marshaller.TaxData().WriteToString(tdd));
        Assert.IsTrue(result.IsValid, result + Environment.NewLine + string.Join(Environment.NewLine, result.SchemaErrors.Select(e => e.ToString()).Concat(result.Failures.Select(f => f.ToString()))));
        Assert.IsEmpty(result.Failures.ToList(), string.Join(Environment.NewLine, result.Failures));
    }
}
