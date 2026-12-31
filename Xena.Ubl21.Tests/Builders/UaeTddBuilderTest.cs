using System.Xml;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Documents;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Uae;
using Xena.Ubl21.Tdd.Uae.Builders;
using Xena.Ubl21.Tdd.Uae.V10;

namespace Xena.Ubl21.Tests.Builders;

/// <summary>The builders of the UAE TDD 1.0 (as the tests of phax peppol-uae): every TDD they make is valid by the rules in force.</summary>
[TestClass]
public sealed class UaeTddBuilderTest
{
    private static readonly string Phax = Path.Combine(AppContext.BaseDirectory, "Resources", "tdd", "uae", "phax");

    private static readonly TddRuleSet Rules = UaeTddRules.V105;

    public static IEnumerable<object[]> Invoices() => Files("billing/inv");

    public static IEnumerable<object[]> CreditNotes() => Files("billing/cn");

    [TestMethod]
    public void BasicMinimal()
    {
        var tdd = Header(UaeTddDocumentTypeCode.Submit)
            .WithReportedTransaction(t =>
            {
                Minimal(t, "380");
                t.TransportHeaderId = "my-sbdh-uuid-12345678";
                t.SellerTaxId = "123456789";
                t.SellerTaxSchemeId = "VAT";
                t.BuyerId = "11223344";
                t.BuyerIdSchemeId = "AE:TIN";
            })
            .BuildOrThrow();
        AssertValid(tdd);
    }

    [TestMethod]
    public void BasicMaximal()
    {
        var tdd = Header(UaeTddDocumentTypeCode.Submit)
            .WithReportedTransaction(t =>
            {
                Minimal(t, "380");
                t.TransportHeaderId = "my-sbdh-uuid-12345678";
                t.IssueTime = new XmlOffsetTime(new TimeOnly(20, 8), TimeSpan.Zero);
                t.TaxCurrencyCode = "EUR";
                t.SellerTaxId = "123456789";
                t.SellerTaxSchemeId = "VAT";
                t.BuyerId = "11223344";
                t.BuyerIdSchemeId = "AE:TIN";
                t.TaxTotalAmountTaxCurrency = 500m;
                t.AddCustomContent(new UaeTdd10CustomContent("ID1", "val1"));
            })
            .BuildOrThrow();
        var xml = AssertValid(tdd);
        StringAssert.Contains(xml, "<cbc:TaxCurrencyCode>EUR</cbc:TaxCurrencyCode>");
    }

    [TestMethod]
    [DynamicData(nameof(Invoices))]
    public void FromInvoice(string file)
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, file));
        var tdd = Header(UaeTddDocumentTypeCode.Submit)
            .WithReportedTransaction(t =>
            {
                t.TransportHeaderId = "my-sbdh-uuid-12345678";
                t.InitFromInvoice(invoice);
            })
            .BuildOrThrow();
        AssertValid(tdd);
        Assert.AreEqual(invoice.ID!.Value, tdd.ReportedTransaction[0].ReportedDocument!.ID!.Value);
    }

    [TestMethod]
    [DynamicData(nameof(CreditNotes))]
    public void FromCreditNote(string file)
    {
        var creditNote = Ubl21Marshaller.CreditNote().Read(Path.Combine(Phax, file));
        var tdd = Header(UaeTddDocumentTypeCode.Submit)
            .WithReportedTransaction(t => t.InitFromCreditNote(creditNote))
            .BuildOrThrow();
        AssertValid(tdd);
        Assert.AreEqual("CreditNote", tdd.ReportedTransaction[0].SourceDocument!.ExtensionContent!.Any!.LocalName);
    }

    [TestMethod]
    public void SourceDocumentLeavesOutEmbeddedAttachments()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "billing/inv/Standard invoice - Extensive.xml"));
        invoice.AdditionalDocumentReference.Add(new DocumentReferenceType
        {
            ID = new IDType("att"),
            Attachment = new AttachmentType { EmbeddedDocumentBinaryObject = new EmbeddedDocumentBinaryObjectType([1, 2, 3]) { MimeCode = "application/pdf", Filename = "a.pdf" } },
        });
        var builder = new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit).InitFromInvoice(invoice);
        Assert.IsFalse(builder.SourceDocument!.OuterXml.Contains("EmbeddedDocumentBinaryObject", StringComparison.Ordinal));
        Assert.IsNotNull(invoice.AdditionalDocumentReference[^1].Attachment!.EmbeddedDocumentBinaryObject, "the invoice itself is not changed");
    }

    [TestMethod]
    public void Btae20FromInvoice()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "billing/inv/Exports.xml"));
        var builder = new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit) { TransportHeaderId = "my-sbdh-uuid-12345678" }
            .InitFromInvoice(invoice);
        Assert.HasCount(1, builder.CustomContents);
        Assert.AreEqual(UaeTdd10ReportedTransactionBuilder.CustomContentIdBtae20, builder.CustomContents[0].Id);
        Assert.AreEqual("913621.44", builder.CustomContents[0].Value);

        builder.InitFromInvoice(invoice);
        Assert.HasCount(1, builder.CustomContents, "taken once only");
        var transaction = builder.Build();
        Assert.IsNotNull(transaction);
        Assert.HasCount(1, transaction.CustomContent);
        Assert.AreEqual("BTAE-20", transaction.CustomContent[0].ID!.Value);
        Assert.AreEqual("913621.44", transaction.CustomContent[0].ValueElement!.Value);
    }

    [TestMethod]
    public void Btae20FromCreditNote()
    {
        var creditNote = Ubl21Marshaller.CreditNote().Read(Path.Combine(Phax, "billing/cn/Disclosed agent billing tax credit note.xml"));
        Assert.IsEmpty(new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit).InitFromCreditNote(creditNote).CustomContents);

        creditNote.AdditionalDocumentReference.Add(new DocumentReferenceType
        {
            ID = new IDType("AED"),
            DocumentTypeCode = new DocumentTypeCodeType(UaeTdd10ReportedTransactionBuilder.DocumentTypeCodeAedTotalInclVat),
            DocumentDescription = [new DocumentDescriptionType(" 1234.56 ")],
        });
        var builder = new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit).InitFromCreditNote(creditNote);
        Assert.HasCount(1, builder.CustomContents);
        Assert.AreEqual("1234.56", builder.CustomContents[0].Value);
    }

    [TestMethod]
    public void FailedWithReportedDocument()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "billing/inv/Commercial invoice.xml"));
        var tdd = Header(UaeTddDocumentTypeCode.Failed).WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow();
        AssertValid(tdd);
        Assert.IsNotNull(tdd.ReportedTransaction[0].ReportedDocument);
    }

    [TestMethod]
    public void FailedWithoutReportedDocument()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "billing/inv/Commercial invoice.xml"));
        invoice.CustomizationID = null;
        invoice.ID = null;
        var builder = Header(UaeTddDocumentTypeCode.Failed).WithReportedTransaction(t => t.InitFromInvoice(invoice));
        var tdd = builder.BuildOrThrow();
        AssertValid(tdd);
        Assert.IsNull(tdd.ReportedTransaction[0].ReportedDocument);
        Assert.IsFalse(builder.Log.HasErrors, "the TDD is built");
        Assert.IsTrue(builder.Log.Warnings.Any(), "the missing fields are still reported, as warnings");
    }

    [TestMethod]
    public void SubmitNeedsReportedDocument()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "billing/inv/Commercial invoice.xml"));
        invoice.ID = null;
        var builder = Header(UaeTddDocumentTypeCode.Submit).WithReportedTransaction(t => t.InitFromInvoice(invoice));
        Assert.IsNull(builder.ReportedTransaction);
        Assert.IsNull(builder.Build());
        Assert.IsTrue(builder.Log.Errors.Any(e => e.Text.EndsWith("ID is missing", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void SellerTaxIdentifierOptional()
    {
        Assert.IsFalse(Minimal(new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit), "380").IsEveryRequiredFieldSet());
        foreach (var code in new[] { "480", "81" })
        {
            var transaction = Minimal(new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit), code);
            Assert.IsTrue(transaction.IsEveryRequiredFieldSet());
            AssertValid(Header(UaeTddDocumentTypeCode.Submit).WithReportedTransaction(t => Minimal(t, code)).BuildOrThrow());

            var withScheme = Minimal(new UaeTdd10ReportedTransactionBuilder(UaeTddDocumentTypeCode.Submit), code);
            withScheme.SellerTaxSchemeId = "VAT";
            Assert.IsFalse(withScheme.IsEveryRequiredFieldSet());
        }
    }

    [TestMethod]
    public void SellerAdditionalTaxIdentifier()
    {
        AssertValid(Header(UaeTddDocumentTypeCode.Submit).WithReportedTransaction(t => Additional(Minimal(t, "380"), "123456789", "VAT", "TIN")).BuildOrThrow());
        Assert.IsFalse(Additional(Minimal(new(UaeTddDocumentTypeCode.Submit), "380"), "123456789", "VAT", "VAT").IsEveryRequiredFieldSet());
        Assert.IsFalse(Additional(Minimal(new(UaeTddDocumentTypeCode.Submit), "380"), "123456789", "TAX", "TIN").IsEveryRequiredFieldSet());
        Assert.IsFalse(Additional(Minimal(new(UaeTddDocumentTypeCode.Submit), "480"), null, null, "TIN").IsEveryRequiredFieldSet());
    }

    [TestMethod]
    public void IsEveryRequiredFieldSetLog()
    {
        var builder = new UaeTdd10Builder();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet());
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        Assert.IsNotEmpty(log.Messages);
        Assert.AreEqual(log.Messages.Count, log.Errors.Count());
        StringAssert.Contains(log.Messages[0].Text, "is missing");
        Assert.IsEmpty(builder.Log.Messages, "the builder's own log is not used");
    }

    [TestMethod]
    public void LogListener()
    {
        var errors = new List<string>();
        var builder = new UaeTdd10Builder { Log = new TddBuildLog(m => errors.Add(m.Text)), DocumentTypeCode = UaeTddDocumentTypeCode.Submit };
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
        Assert.ThrowsExactly<TddBuildException>(() => builder.BuildOrThrow());
    }

    [TestMethod]
    public void ReportedTransactionNeedsDocumentTypeCode() =>
        Assert.ThrowsExactly<InvalidOperationException>(() => new UaeTdd10Builder().WithReportedTransaction(_ => { }));

    [TestMethod]
    public void ParticipantChecks()
    {
        var builder = Header(UaeTddDocumentTypeCode.Submit).WithReportedTransaction(t => Minimal(t, "480"));
        builder.ReceivingParty = PeppolParticipantId.WithDefaultScheme("0235:c5id");
        builder.ReportersRepresentative = new PeppolParticipantId("bad", "0242:1");
        builder.ReportingParty = new PeppolParticipantId(PeppolParticipantId.DefaultScheme, "12:x");
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        CollectionAssert.AreEqual(
            new[]
            {
                "Error in Peppol UAE TDD 1.0 builder: ReportingParty identifier value '12:x' is invalid for scheme 'iso6523-actorid-upis'",
                "Error in Peppol UAE TDD 1.0 builder: ReceivingParty identifier value '0235:c5id' must use the 0242 identifier scheme",
                "Error in Peppol UAE TDD 1.0 builder: ReportersRepresentative identifier scheme 'bad' is invalid",
            },
            log.Messages.Select(m => m.Text).ToArray());
    }

    [TestMethod]
    public void HeaderParties()
    {
        var tdd = Header(UaeTddDocumentTypeCode.Submit).WithReportedTransaction(t => Minimal(t, "480")).BuildOrThrow();
        Assert.AreEqual("c1id", tdd.ReportingParty!.EndpointID!.Value);
        Assert.AreEqual("0235", tdd.ReportingParty.EndpointID.SchemeID);
        Assert.AreEqual("987654", tdd.ReportersRepresentative!.PartyIdentification[0].ID!.Value);
        Assert.AreEqual("0242", tdd.ReportersRepresentative.PartyIdentification[0].ID!.SchemeID);
        Assert.AreEqual("S", tdd.DocumentTypeCode!.Value);
        Assert.AreEqual(UaeTdd10Builder.DefaultCustomizationId, tdd.CustomizationID!.Value);
        Assert.IsNotNull(tdd.IssueTime!.Value.Offset);
    }

    internal static IEnumerable<object[]> Files(string folder) =>
        Directory.GetFiles(Path.Combine(Phax, folder), "*.xml")
            .Select(f => Path.GetRelativePath(Phax, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .Select(f => new object[] { f });

    [TestMethod]
    public void LocalIssueTimeStaysLocal()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "billing/inv/Standard tax invoice.xml"));
        invoice.IssueTime = new IssueTimeType(new XmlOffsetTime(new TimeOnly(10, 0, 0, 123, 456)));
        var tdd = Header(UaeTddDocumentTypeCode.Submit).WithReportedTransaction(t =>
        {
            t.TransportHeaderId = "my-sbdh-uuid-12345678";
            t.InitFromInvoice(invoice);
        }).BuildOrThrow();
        Assert.AreEqual(new XmlOffsetTime(new TimeOnly(10, 0, 0, 123)), tdd.ReportedTransaction[0].ReportedDocument!.IssueTime!.Value);
    }

    [TestMethod]
    public void ParticipantSchemeIgnoresCase()
    {
        Assert.IsNull(PeppolParticipantId.Create("ISO6523-ACTORID-UPIS", "abc"));
        Assert.AreEqual(new PeppolParticipantId("iso6523-actorid-upis", "0088:abc"), PeppolParticipantId.Create("ISO6523-ACTORID-UPIS", "0088:ABC"));
    }

    [TestMethod]
    public void ParticipantNeedsSchemeAndIdentifier()
    {
        foreach (var value in new[] { "12345", ":12345", "0088:" })
        {
            var builder = Header(UaeTddDocumentTypeCode.Submit);
            builder.ReportingParty = PeppolParticipantId.Create("abc-def-ghi", value);
            var log = new TddBuildLog();
            Assert.IsFalse(builder.IsEveryRequiredFieldSet(log), value);
            Assert.IsTrue(log.Messages.Any(m => m.Text.Contains("must be of the form 'scheme:identifier'", StringComparison.Ordinal)), value);
        }
    }

    private static UaeTdd10Builder Header(UaeTddDocumentTypeCode code) => new()
    {
        DocumentTypeCode = code,
        DocumentScope = UaeTddDocumentScope.Domestic,
        ReporterRole = UaeTddReporterRole.Sender,
        ReportingParty = PeppolParticipantId.WithDefaultScheme("0235:c1id"),
        ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:c5id"),
        ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
    };

    private static UaeTdd10ReportedTransactionBuilder Minimal(UaeTdd10ReportedTransactionBuilder t, string documentTypeCode)
    {
        t.CustomizationId = "urn:peppol:pint:billing-1@ae-1";
        t.ProfileId = "urn:peppol:bis:billing";
        t.Id = "invoice-1";
        t.Uuid = "19e2c9a3-b000-4fb0-9bd5-a9c4ebda2358";
        t.IssueDate = new DateOnly(2025, 9, 20);
        t.DocumentTypeCode = documentTypeCode;
        t.DocumentCurrencyCode = "AED";
        t.SellerName = "Seller Legal Name";
        t.BuyerTaxId = "987654321";
        t.BuyerName = "Buyer Legal Name";
        t.TaxTotalAmountDocumentCurrency = 123.45m;
        t.TaxExclusiveTotalAmount = 1200m;
        var xml = new XmlDocument();
        xml.LoadXml("<Invoice xmlns='urn:oasis:names:specification:ubl:schema:xsd:Invoice-2'>\n... omitted for brevity ...\n</Invoice>");
        t.SourceDocument = xml.DocumentElement;
        return t;
    }

    private static UaeTdd10ReportedTransactionBuilder Additional(UaeTdd10ReportedTransactionBuilder t, string? taxId, string? scheme, string additionalScheme)
    {
        t.SellerTaxId = taxId;
        t.SellerTaxSchemeId = scheme;
        t.SellerAdditionalTaxId = "1234567890";
        t.SellerAdditionalTaxSchemeId = additionalScheme;
        return t;
    }

    private static string AssertValid(TaxDataType tdd)
    {
        var xml = UaeTdd10Marshaller.TaxData().WriteToString(tdd);
        var result = Rules.ValidateString(xml);
        Assert.IsTrue(result.IsValid, result + Environment.NewLine + string.Join(Environment.NewLine, result.SchemaErrors.Select(e => e.ToString()).Concat(result.Failures.Select(f => f.ToString()))));
        Assert.IsEmpty(result.Failures.ToList(), string.Join(Environment.NewLine, result.Failures));
        return xml;
    }
}
