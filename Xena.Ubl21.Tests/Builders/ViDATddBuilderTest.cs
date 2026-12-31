using System.Xml.Linq;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Builders.Parts;
using Xena.Ubl21.Tdd.Vida;
using Xena.Ubl21.Tdd.Vida.Builders;
using Xena.Ubl21.Tdd.Vida.V110;

namespace Xena.Ubl21.Tests.Builders;

/// <summary>
/// The builders of the ViDA TDD 1.1.0 (as the tests of phax peppol-vida): every TDD they make is valid by the rules 1.1.0, and the TDDs
/// made of the source documents of the OpenPeppol ViDA pilot testing equal its sample TDDs.
/// </summary>
[TestClass]
public sealed class ViDATddBuilderTest
{
    private const string TransmissionUuid = "61fa4ea4-7d1e-42de-8c28-4ff6ffff1e73";

    private static readonly string Phax = Path.Combine(AppContext.BaseDirectory, "Resources", "tdd", "vida", "phax");

    private static readonly TddRuleSet Rules = ViDATddRules.V110;

    public static IEnumerable<object[]> Invoices() => Files("invoice/good");

    public static IEnumerable<object[]> CreditNotes() => Files("creditnote/good");

    public static IEnumerable<object[]> PilotTestData() =>
        Directory.GetFiles(Path.Combine(Phax, "vida-pilot-testing"), "*.PeppolBIS.xml", SearchOption.AllDirectories)
            .Select(f => Path.GetRelativePath(Phax, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .Select(f => new object[] { f });

    [TestMethod]
    public void InvoiceUuidSpecTestVectors()
    {
        Assert.AreEqual("62fd54e5-8689-57a6-95a7-600c86734ea0", ViDAInvoiceUuid.Of("DE811569869", "380", "INV-2025-0046", new DateOnly(2025, 2, 10)).ToString());
        Assert.AreEqual("81270c84-bfb1-5a12-8314-8887ee7d3e27", ViDAInvoiceUuid.Of("BE0477472701", "380", "INV-2025-0001", new DateOnly(2025, 1, 10)).ToString());
        Assert.AreEqual("936d1327-0863-5632-ac82-30001c004e01", ViDAInvoiceUuid.Of("DE811569869", "389", "INV-2025-0046", new DateOnly(2025, 2, 10)).ToString());
        Assert.AreEqual("9a787cd0-ef99-5bd1-ad5d-daf020699cf2", ViDAInvoiceUuid.Of("FR40303265045", "261", "CN-2025-0003", new DateOnly(2025, 2, 5)).ToString());
    }

    [TestMethod]
    public void InvoiceUuidNormalization()
    {
        var expected = ViDAInvoiceUuid.Of("DE811569869", "380", "INV-2025-0046", new DateOnly(2025, 2, 10));
        Assert.AreEqual(expected, ViDAInvoiceUuid.Of("\n        DE811569869\n      ", "  380  ", "\tINV-2025-0046 ", new DateOnly(2025, 2, 10)));
        Assert.AreEqual("a5bcb919-b2b9-535c-9c19-60a869f7615d", ViDAInvoiceUuid.Of("ATU99887766", "380", "NW-HP-001 - AT-DK", new DateOnly(2026, 2, 10)).ToString());
        Assert.AreEqual("DE811569869 380 INV-2025-0046 2025-02-10", ViDAInvoiceUuid.Input(" DE811569869", "380", "INV-2025-0046", new DateOnly(2025, 2, 10)));
    }

    [TestMethod]
    public void MinimumForSender()
    {
        var tdd = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t =>
        {
            Minimal(t);
            t.WithTaxTotalDocumentCurrency(x =>
            {
                x.TaxAmount = 0;
                x.AddTaxSubtotal(y =>
                {
                    y.TaxableAmount = 100;
                    y.TaxAmount = 0;
                    y.WithTaxCategory(z =>
                    {
                        z.Percentage = 0;
                        z.TaxSchemeId = "VAT";
                    });
                });
            });
            t.AddDocumentLine(l => Line(l, null));
        }).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.AreEqual(TransmissionUuid, tdd.ReportedTransaction[0].TransmissionUUID);
        Assert.AreEqual("62fd54e5-8689-57a6-95a7-600c86734ea0", document.UUID!.Value);
        Assert.IsNull(document.DocumentLine[0].Item!.ClassifiedTaxCategory.FirstOrDefault());
    }

    [TestMethod]
    public void MinimumForReceiver()
    {
        var tdd = Envelope(ViDATddReporterRole.Receiver).WithReportedTransaction(t =>
        {
            Minimal(t);
            t.SellerCountryCode = "DE";
            t.BuyerCountryCode = "SE";
            t.WithTaxTotalDocumentCurrency(x =>
            {
                x.TaxAmount = 0;
                x.AddTaxSubtotal(y =>
                {
                    y.TaxableAmount = 100;
                    y.TaxAmount = 0;
                    y.WithTaxCategory(z =>
                    {
                        z.Id = "AE";
                        z.Percentage = 0;
                        z.TaxSchemeId = "VAT";
                        z.TaxExemptionReason = "Reverse charge";
                    });
                });
            });
            t.AddDocumentLine(l => Line(l, "AE"));
        }).BuildOrThrow();
        AssertValid(tdd);
    }

    [TestMethod]
    public void ReceiverNeedsBuySideFields()
    {
        var builder = new ViDATdd110ReportedTransactionBuilder(ViDATddTaxDataTypeCode.Submit, ViDATddReporterRole.Receiver) { TransmissionUuid = TransmissionUuid };
        Minimal(builder);
        builder.TaxInclusiveTotalAmount = null;
        builder.WithTaxTotalDocumentCurrency(x => ZeroTax(x, y =>
        {
            y.TaxableAmount = 100;
            y.TaxAmount = 0;
            y.WithTaxCategory(z => z.TaxSchemeId = "VAT");
        }));
        builder.AddDocumentLine(l => Line(l, null));
        builder.TaxTotalDocumentCurrency!.TaxAmount = null;
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        var texts = log.Messages.Select(m => m.Text).ToList();
        Assert.HasCount(3, texts, string.Join(Environment.NewLine, texts));
        Assert.IsTrue(texts.All(t => t.Contains("Reporter role 'C3'", StringComparison.Ordinal)), string.Join(Environment.NewLine, texts));

        var sender = new ViDATdd110ReportedTransactionBuilder(ViDATddTaxDataTypeCode.Submit, ViDATddReporterRole.Sender) { TransmissionUuid = TransmissionUuid };
        Minimal(sender);
        sender.TaxInclusiveTotalAmount = null;
        sender.WithTaxTotalDocumentCurrency(x => ZeroTax(x, y =>
        {
            y.TaxableAmount = 100;
            y.TaxAmount = 0;
            y.WithTaxCategory(z => z.TaxSchemeId = "VAT");
        }));
        sender.AddDocumentLine(l => Line(l, null));
        Assert.IsTrue(sender.IsEveryRequiredFieldSet());
        Assert.IsNull(sender.Build()!.ReportedDocument!.MonetaryTotal!.TaxInclusiveAmount);
    }

    [TestMethod]
    public void SellerTaxIdOptionalWhenNotSubjectToVat()
    {
        var builder = new ViDATdd110ReportedTransactionBuilder(ViDATddTaxDataTypeCode.Submit, ViDATddReporterRole.Sender) { TransmissionUuid = TransmissionUuid };
        Minimal(builder);
        builder.SellerTaxId = null;
        builder.WithTaxTotalDocumentCurrency(x => ZeroTax(x, y =>
        {
            y.TaxableAmount = 100;
            y.TaxAmount = 0;
            y.WithTaxCategory(z =>
            {
                z.Id = "S";
                z.Percentage = 0;
                z.TaxSchemeId = "VAT";
            });
        }));
        builder.AddDocumentLine(l => Line(l, null));
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        Assert.AreEqual("Error in Peppol ViDA pilot TDD 1.1.0 ReportedTransaction builder: Seller VAT identifier (BT-31) is missing", log.Messages.Single().Text, string.Join(Environment.NewLine, log.Messages));

        builder.TaxTotalDocumentCurrency!.TaxSubtotal[0].TaxCategory!.ID!.Value = "O";
        Assert.IsTrue(builder.IsEveryRequiredFieldSet());
    }

    [TestMethod]
    public void BuyerNeedsOneField()
    {
        var builder = new ViDATdd110ReportedTransactionBuilder(ViDATddTaxDataTypeCode.Submit, ViDATddReporterRole.Sender) { TransmissionUuid = TransmissionUuid };
        Minimal(builder);
        builder.BuyerTaxId = null;
        builder.WithTaxTotalDocumentCurrency(x => ZeroTax(x, y =>
        {
            y.TaxableAmount = 100;
            y.TaxAmount = 0;
            y.WithTaxCategory(z => z.TaxSchemeId = "VAT");
        }));
        builder.AddDocumentLine(l => Line(l, null));
        Assert.IsFalse(builder.IsEveryRequiredFieldSet());
        builder.BuyerName = "Buyer";
        var log = new TddBuildLog();
        Assert.IsTrue(builder.IsEveryRequiredFieldSet(log), string.Join(Environment.NewLine, log.Messages));
        var buyer = builder.Build()!.ReportedDocument!.AccountingCustomerParty!.Party!;
        Assert.AreEqual("Buyer", buyer.PartyLegalEntity.Single().RegistrationName!.Value);
        Assert.IsEmpty(buyer.PartyTaxScheme);
    }

    [TestMethod]
    [DynamicData(nameof(Invoices))]
    public void FromInvoice(string file)
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, file));
        var tdd = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = TransmissionUuid).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.AreEqual(invoice.ID!.Value, document.ID!.Value);
        Assert.HasCount(invoice.InvoiceLine.Count, document.DocumentLine);
        Assert.IsEmpty(document.PaymentMeans);
    }

    [TestMethod]
    [DynamicData(nameof(CreditNotes))]
    public void FromCreditNote(string file)
    {
        var creditNote = Ubl21Marshaller.CreditNote().Read(Path.Combine(Phax, file));
        var tdd = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t => t.InitFromCreditNote(creditNote).TransmissionUuid = TransmissionUuid).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.HasCount(creditNote.CreditNoteLine.Count, document.DocumentLine);
    }

    [TestMethod]
    public void DisregardWithReportedDocument()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, (string)Invoices().First()[0]));
        var builder = Envelope(ViDATddReporterRole.Sender);
        builder.TaxDataTypeCode = ViDATddTaxDataTypeCode.Disregard;
        builder.DocumentScope = ViDATddDocumentScope.Domestic;
        var tdd = builder.WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = TransmissionUuid).BuildOrThrow();
        AssertValid(tdd);
        var xml = ViDATdd110Marshaller.TaxData().WriteToString(tdd);
        Assert.Contains("ReportedDocument>", xml, xml[..Math.Min(1500, xml.Length)]);
    }

    /// <summary>The TDD made of each source document of the ViDA pilot testing equals its sample TDD (as phax PeppolViDATDD110PilotTestDataFuncTest).</summary>
    [TestMethod]
    [DynamicData(nameof(PilotTestData))]
    public void PilotTestDataEqualsSample(string file)
    {
        var source = Path.Combine(Phax, file);
        var sampleFile = Path.Combine(Path.GetDirectoryName(source)!, "sample-results", Path.GetFileName(source).Replace(".PeppolBIS.xml", ".PeppolBIS.TDD-C3.xml", StringComparison.Ordinal));
        var sample = ViDATdd110Marshaller.TaxData().Read(sampleFile);
        var sampleTransaction = sample.ReportedTransaction[0];

        var builder = new ViDATdd110Builder
        {
            TaxDataTypeCode = ViDATddTaxDataTypeCode.Submit,
            DocumentScope = ViDATddDocumentScope.IntraCommunity,
            ReporterRole = ViDATddReporterRole.Receiver,
            ReportingParty = PeppolParticipantId.WithDefaultScheme("9913:001110-vidapilot.test"),
            ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:001111-vidapilot.test"),
            ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:001110-vidapilot"),
            TaxAuthorityId = "XX",
        };
        if (XDocument.Load(source).Root!.Name.LocalName == "CreditNote")
        {
            var creditNote = Ubl21Marshaller.CreditNote().Read(source);
            builder.WithReportedTransaction(t => t.InitFromCreditNote(creditNote).TransmissionUuid = sampleTransaction.TransmissionUUID);
        }
        else
        {
            var invoice = Ubl21Marshaller.Invoice().Read(source);
            builder.WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = sampleTransaction.TransmissionUUID);
        }

        var tdd = builder.BuildOrThrow();
        AssertValid(tdd);
        var ours = ViDATdd110Marshaller.TaxData().ReadString(ViDATdd110Marshaller.TaxData().WriteToString(tdd)).ReportedTransaction[0];
        Assert.AreEqual(sampleTransaction, ours, file);
    }

    [TestMethod]
    public void SourceWithoutCurrencyIsLogged()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, (string)Invoices().First()[0]));
        foreach (var currency in new string?[] { null, string.Empty })
        {
            invoice.DocumentCurrencyCode = currency is null ? null : new Xena.Ubl21.CommonBasicComponents.DocumentCurrencyCodeType(currency);
            var builder = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = TransmissionUuid);
            Assert.IsNull(builder.ReportedTransaction);
            CollectionAssert.Contains(builder.Log.Messages.Select(m => m.Text).ToList(), "Error in Peppol ViDA pilot TDD 1.1.0 ReportedTransaction builder: DocumentCurrencyCode is missing");
            var exception = Assert.ThrowsExactly<TddBuildException>(builder.BuildOrThrow);
            CollectionAssert.Contains(exception.Messages.Select(m => m.Text).ToList(), "Error in Peppol ViDA pilot TDD 1.1.0 ReportedTransaction builder: DocumentCurrencyCode is missing");
        }
    }

    [TestMethod]
    public void IncompleteOptionalPartsDoNotStopTheTdd()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, (string)Invoices().First()[0]));
        invoice.PaymentMeans.Add(new Xena.Ubl21.CommonAggregateComponents.PaymentMeansType());
        invoice.InvoiceLine[0].Item!.CommodityClassification.Add(new Xena.Ubl21.CommonAggregateComponents.CommodityClassificationType
        {
            ItemClassificationCode = new Xena.Ubl21.CommonBasicComponents.ItemClassificationCodeType("12345"),
        });
        var builder = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = TransmissionUuid);
        AssertValid(builder.BuildOrThrow());
        Assert.IsFalse(builder.Log.HasErrors, string.Join(Environment.NewLine, builder.Log.Messages));
        Assert.HasCount(2, builder.Log.Warnings.Where(m => m.Text.Contains("could not be built", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void TaxCurrencyTotalWithoutBreakdownFirst()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, (string)Invoices().First()[0]));
        var currency = invoice.DocumentCurrencyCode!.Value!;
        invoice.TaxCurrencyCode = new Xena.Ubl21.CommonBasicComponents.TaxCurrencyCodeType(currency);
        invoice.TaxTotal.Insert(0, new Xena.Ubl21.CommonAggregateComponents.TaxTotalType { TaxAmount = new Xena.Ubl21.CommonBasicComponents.TaxAmountType(invoice.TaxTotal[0].TaxAmount!.Value) { CurrencyID = currency } });
        var tdd = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = TransmissionUuid).BuildOrThrow();
        Assert.IsNotEmpty(AssertValid(tdd).TaxTotal.Single().TaxSubtotal);
    }

    [TestMethod]
    public void RoleChangedAfterTheTransaction()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, (string)Invoices().First()[0]));
        var builder = Envelope(ViDATddReporterRole.Sender).WithReportedTransaction(t => t.InitFromInvoice(invoice).TransmissionUuid = TransmissionUuid);
        builder.ReporterRole = ViDATddReporterRole.Receiver;
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        StringAssert.Contains(log.Messages.Single().Text, "built for another TaxDataTypeCode and ReporterRole");
        builder.ReporterRole = ViDATddReporterRole.Sender;
        Assert.IsTrue(builder.IsEveryRequiredFieldSet());
    }

    [TestMethod]
    public void ReportedTransactionNeedsTypeAndRole()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => new ViDATdd110Builder { ReporterRole = ViDATddReporterRole.Sender }.WithReportedTransaction(_ => { }));
        Assert.ThrowsExactly<InvalidOperationException>(() => new ViDATdd110Builder { TaxDataTypeCode = ViDATddTaxDataTypeCode.Submit }.WithReportedTransaction(_ => { }));
    }

    [TestMethod]
    public void MissingFields()
    {
        var log = new TddBuildLog();
        Assert.IsFalse(new ViDATdd110Builder().IsEveryRequiredFieldSet(log));
        Assert.IsTrue(log.Messages[0].Text.Contains("is missing", StringComparison.Ordinal));

        var messages = new List<TddBuildMessage>();
        var builder = new ViDATdd110Builder { Log = new TddBuildLog(messages.Add), TaxDataTypeCode = ViDATddTaxDataTypeCode.Submit, ReporterRole = ViDATddReporterRole.Sender };
        builder.WithReportedTransaction(_ => { });
        Assert.IsNull(builder.ReportedTransaction);
        CollectionAssert.Contains(messages.Select(m => m.Text).ToList(), "Error in Peppol ViDA pilot TDD 1.1.0 ReportedTransaction builder: Invoice Transmission UUID (TDT-018) is missing");
        Assert.IsNull(builder.Build());
    }

    internal static IEnumerable<object[]> Files(string folder) =>
        Directory.GetFiles(Path.Combine(Phax, folder), "*.xml")
            .Select(f => Path.GetRelativePath(Phax, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .Select(f => new object[] { f });

    private static ViDATdd110Builder Envelope(ViDATddReporterRole role) => new()
    {
        TaxDataTypeCode = ViDATddTaxDataTypeCode.Submit,
        DocumentScope = ViDATddDocumentScope.IntraCommunity,
        ReporterRole = role,
        ReportingParty = PeppolParticipantId.WithDefaultScheme("9915:c1id"),
        ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:c5id"),
        ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
        TaxAuthorityId = "XX",
    };

    private static void Minimal(ViDATdd110ReportedTransactionBuilder t)
    {
        t.TransmissionUuid = TransmissionUuid;
        t.CustomizationId = "urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0";
        t.ProfileId = "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0";
        t.Id = "INV-2025-0046";
        t.IssueDate = new DateOnly(2025, 2, 10);
        t.DocumentTypeCode = "380";
        t.DocumentCurrencyCode = "EUR";
        t.SellerTaxId = "DE811569869";
        t.BuyerTaxId = "SE556677889901";
        t.LineExtensionAmount = t.TaxExclusiveTotalAmount = t.TaxInclusiveTotalAmount = t.PayableAmount = 100;
    }

    private static void ZeroTax(TddTaxTotalBuilder total, Action<TddTaxSubtotalBuilder> subtotal)
    {
        total.TaxAmount = 0;
        total.AddTaxSubtotal(subtotal);
    }

    private static void Line(ViDATdd110DocumentLineBuilder l, string? category)
    {
        l.Id = "1";
        l.Quantity = 1;
        l.QuantityUnit = "H87";
        l.LineExtensionAmount = 100;
        l.PriceAmount = 100;
        l.WithItem(i =>
        {
            i.Name = "Great Good";
            if (category is not null)
            {
                i.WithClassifiedTaxCategory(c =>
                {
                    c.Id = category;
                    c.Percentage = 0;
                    c.TaxSchemeId = "VAT";
                });
            }
        });
    }

    private static ReportedDocumentType AssertValid(TaxDataType tdd)
    {
        var result = Rules.ValidateString(ViDATdd110Marshaller.TaxData().WriteToString(tdd));
        Assert.IsTrue(result.IsValid, string.Join(Environment.NewLine, result.SchemaErrors.Select(e => e.ToString()).Concat(result.Errors.Select(f => f.ToString()))));
        return tdd.ReportedTransaction[0].ReportedDocument!;
    }
}
