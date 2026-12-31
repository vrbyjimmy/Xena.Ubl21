using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Sk;
using Xena.Ubl21.Tdd.Sk.Builders;
using Xena.Ubl21.Tdd.Sk.V10;

namespace Xena.Ubl21.Tests.Builders;

/// <summary>The builders of the Slovak TDD 1.1.0 (as the tests of phax peppol-sk): every TDD they make is valid by the rules 1.1.0.</summary>
[TestClass]
public sealed class SkTddBuilderTest
{
    private static readonly string Phax = Path.Combine(AppContext.BaseDirectory, "Resources", "tdd", "sk", "phax");

    private static readonly TddRuleSet Rules = SkTddRules.V110;

    public static IEnumerable<object[]> Invoices() => Files("invoice/good");

    public static IEnumerable<object[]> CreditNotes() => Files("creditnote/good");

    [TestMethod]
    [DataRow("E", 0)]
    [DataRow("O", null)]
    public void BasicMinimal(string category, int? percentage)
    {
        var tdd = Header().WithReportedTransaction(t =>
        {
            Minimal(t, "EUR");
            if (category == "E")
            {
                t.SellerTaxId = "DE11223344";
                t.BuyerTaxId = "AT987654321";
            }
            else
            {
                t.SellerCountryCode = "SK";
            }

            t.WithTaxTotalDocumentCurrency(x =>
            {
                x.TaxAmount = 0;
                x.AddTaxSubtotal(y =>
                {
                    y.TaxableAmount = 1200;
                    y.TaxAmount = 0;
                    y.WithTaxCategory(z =>
                    {
                        z.Id = category;
                        z.Percentage = percentage;
                        z.SetTaxSchemeVat();
                        z.TaxExemptionReason = category == "E" ? "Exempt" : "Not subject to VAT";
                    });
                });
            });
            t.LineExtensionAmount = t.TaxExclusiveTotalAmount = t.TaxInclusiveTotalAmount = t.PayableAmount = 1200;
            t.AddDocumentLine(l => Line(l, category, percentage));
        }).BuildOrThrow();
        AssertValid(tdd);
    }

    [TestMethod]
    public void BasicMaximal()
    {
        var tdd = Header().WithReportedTransaction(t =>
        {
            Minimal(t, "AED");
            t.IssueTime = new XmlOffsetTime(new TimeOnly(20, 8), TimeSpan.Zero);
            t.TaxCurrencyCode = "EUR";
            t.SellerTaxId = "DE11223344";
            t.SellerCountryCode = "SK";
            t.BuyerTaxId = "SK987654321";
            t.BuyerCountryCode = "SK";
            t.TaxRepresentativeId = "CH000111222";
            t.TaxRepresentativeCountryCode = "CH";
            t.WithTaxTotalDocumentCurrency(x =>
            {
                x.TaxAmount = 120;
                x.AddTaxSubtotal(y =>
                {
                    y.TaxableAmount = 1200;
                    y.TaxAmount = 120;
                    y.WithTaxCategory(z =>
                    {
                        z.Id = "S";
                        z.Percentage = 10;
                        z.TaxSchemeId = "VAT";
                    });
                });
            });
            t.WithTaxTotalTaxCurrency(x => x.TaxAmount = 500);
            t.LineExtensionAmount = t.TaxExclusiveTotalAmount = 1200;
            t.TaxInclusiveTotalAmount = t.PayableAmount = 1320;
            t.AllowanceTotalAmount = t.ChargeTotalAmount = t.PayableRoundingAmount = 0;
            t.AddDocumentLine(l => Line(l, "S", 10));
        }).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.HasCount(2, document.TaxTotal);
        Assert.AreEqual("CH", document.TaxRepresentativeParty!.PostalAddress!.Country!.IdentificationCode!.Value);
    }

    [TestMethod]
    [DynamicData(nameof(Invoices))]
    public void FromInvoice(string file)
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, file));
        var tdd = Header().WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.AreEqual(invoice.ID!.Value, document.ID!.Value);
        Assert.HasCount(invoice.InvoiceLine.Count, document.DocumentLine);
    }

    [TestMethod]
    [DynamicData(nameof(CreditNotes))]
    public void FromCreditNote(string file)
    {
        var creditNote = Ubl21Marshaller.CreditNote().Read(Path.Combine(Phax, file));
        var tdd = Header().WithReportedTransaction(t => t.InitFromCreditNote(creditNote)).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.HasCount(creditNote.CreditNoteLine.Count, document.DocumentLine);
    }

    [TestMethod]
    public void ReportedDocumentUuid()
    {
        var builder = FromInvoiceFile("sk-uuid-inputs.xml");
        var uuid = builder.Build()!.ReportedDocument!.UUID!.Value;
        Assert.AreEqual(Uuid5.FromUtf8(SkTdd110ReportedTransactionBuilder.UuidNamespace, "0245 2020000001 380 SK-UUID-1 2026-06-03").ToString(), uuid);
        Assert.AreEqual("90d197a7-48ce-51e0-a249-3726f7544f70", uuid);

        var trimmed = FromInvoiceFile("sk-uuid-inputs.xml");
        trimmed.SellerEndpointIdSchemeId = "  0245\t";
        trimmed.SellerEndpointId = " 2020000001\n";
        trimmed.DocumentTypeCode = "\n380 ";
        trimmed.Id = "  SK-UUID-1  ";
        var transaction = trimmed.Build()!;
        Assert.AreEqual(uuid, transaction.ReportedDocument!.UUID!.Value);
        Assert.AreEqual("  SK-UUID-1  ", transaction.ReportedDocument.ID!.Value);
    }

    [TestMethod]
    public void EmptyUuidInputFailsBuild()
    {
        foreach (var change in new Action<SkTdd110ReportedTransactionBuilder>[]
        {
            t => t.SellerEndpointIdSchemeId = "  ", t => t.SellerEndpointId = "\t", t => t.DocumentTypeCode = " ", t => t.Id = "\n",
            t => t.SellerEndpointIdSchemeId = null, t => t.SellerEndpointId = null, t => t.DocumentTypeCode = null, t => t.Id = null,
            t => t.IssueDate = null,
        })
        {
            var builder = FromInvoiceFile("sk-uuid-inputs.xml");
            change(builder);
            Assert.IsFalse(builder.IsEveryRequiredFieldSet());
            Assert.IsNull(builder.Build());
        }
    }

    [TestMethod]
    public void BuyerLegalRegistrationId()
    {
        var builder = FromInvoiceFile("base-example.xml");
        Assert.AreEqual("39937423947", builder.BuyerLegalRegistrationId);
        Assert.AreEqual("0183", builder.BuyerLegalRegistrationIdSchemeId);
        var companyId = builder.Build()!.ReportedDocument!.AccountingCustomerParty!.Party!.PartyLegalEntity[0].CompanyID!;
        Assert.AreEqual("39937423947", companyId.Value);
        Assert.AreEqual("0183", companyId.SchemeID);

        builder.BuyerLegalRegistrationId = null;
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        Assert.HasCount(1, log.Messages);
    }

    [TestMethod]
    public void TaxRepresentativeNeedsBothFields()
    {
        var builder = FromInvoiceFile("base-example.xml");
        builder.TaxRepresentativeCountryCode = "CH";
        var log = new TddBuildLog();
        Assert.IsFalse(builder.IsEveryRequiredFieldSet(log));
        Assert.HasCount(1, log.Messages);
        builder.TaxRepresentativeId = "CH000111222";
        Assert.IsTrue(builder.IsEveryRequiredFieldSet());
        builder.TaxRepresentativeCountryCode = null;
        Assert.IsFalse(builder.IsEveryRequiredFieldSet());
    }

    [TestMethod]
    public void PriceBaseQuantity()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice/good/Allowance-example.xml"));
        var line = new SkTdd110DocumentLineBuilder("EUR").InitFromInvoiceLine(invoice.InvoiceLine[1]);
        Assert.AreEqual(200m, line.PriceAmount);
        Assert.AreEqual(2m, line.PriceBaseQuantity);
        Assert.AreEqual("C62", line.PriceBaseQuantityUnitCode);

        line.PriceBaseQuantityUnitCode = "H87";
        var log = new TddBuildLog();
        Assert.IsFalse(line.IsEveryRequiredFieldSet(log));
        Assert.HasCount(1, log.Messages);
        StringAssert.Contains(log.Messages[0].Text, "PriceBaseQuantityUnitCode 'H87'");

        line.PriceBaseQuantity = null;
        line.PriceBaseQuantityUnitCode = "C62";
        Assert.IsFalse(line.IsEveryRequiredFieldSet());

        // a builder used again takes the price of the new line only
        line.InitFromInvoiceLine(invoice.InvoiceLine[2]);
        Assert.IsNull(line.PriceBaseQuantity);
        Assert.IsNull(line.Build()!.Price!.BaseQuantity);
    }

    [TestMethod]
    public void PriceBaseQuantityOfCreditNote()
    {
        var creditNote = Ubl21Marshaller.CreditNote().Read(Path.Combine(Phax, "creditnote/good/base-creditnote-correction.xml"));
        creditNote.CreditNoteLine[0].Price!.PriceAmount!.Value = 800;
        creditNote.CreditNoteLine[0].Price!.BaseQuantity = new BaseQuantityType { Value = 2, UnitCode = "DAY" };
        var tdd = Header().WithReportedTransaction(t => t.InitFromCreditNote(creditNote)).BuildOrThrow();
        AssertValid(tdd);
        StringAssert.Contains(SkTdd10Marshaller.TaxData().WriteToString(tdd), "<cbc:BaseQuantity unitCode=\"DAY\">2</cbc:BaseQuantity>");
    }

    [TestMethod]
    public void DirectDebit()
    {
        var builder = FromInvoiceFile("sk-direct-debit.xml");
        var paymentMeans = builder.Build()!.ReportedDocument!.PaymentMeans;
        Assert.HasCount(1, paymentMeans);
        Assert.AreEqual("59", paymentMeans[0].PaymentMeansCode!.Value);
        Assert.IsNotNull(paymentMeans[0].PaymentMandate);
    }

    [TestMethod]
    public void TaxPointDateAndPeriodDescriptionCode()
    {
        var taxPoint = FromInvoiceFile("sk-tax-point-date.xml");
        Assert.IsNotNull(taxPoint.TaxPointDate);
        Assert.AreEqual(taxPoint.TaxPointDate, taxPoint.Build()!.ReportedDocument!.TaxPointDate!.Value.Date);

        var period = FromInvoiceFile("sk-invoice-period-description-code.xml");
        Assert.IsNotNull(period.InvoicePeriodDescriptionCode);
        Assert.AreEqual(period.InvoicePeriodDescriptionCode, period.Build()!.ReportedDocument!.InvoicePeriod!.DescriptionCode[0].Value);
    }

    [TestMethod]
    public void VatPartyTaxScheme()
    {
        var builder = FromInvoiceFile("sk-tax-scheme-order.xml");
        var document = builder.Build()!.ReportedDocument!;
        foreach (var party in new[] { document.AccountingSupplierParty!.Party!, document.AccountingCustomerParty!.Party! })
        {
            Assert.IsTrue(party.PartyTaxScheme.All(s => s.TaxScheme!.ID!.Value == "VAT"));
        }

        Assert.AreEqual(builder.SellerTaxId, document.AccountingSupplierParty!.Party!.PartyTaxScheme[0].CompanyID!.Value);
    }

    [TestMethod]
    public void LineLeftOutFailsTheBuild()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice/good/Allowance-example.xml"));
        invoice.InvoiceLine[1].Price!.BaseQuantity!.UnitCode = "H87";
        var builder = Header().WithReportedTransaction(t => t.InitFromInvoice(invoice));
        Assert.IsNull(builder.ReportedTransaction);
        var exception = Assert.ThrowsExactly<TddBuildException>(builder.BuildOrThrow);
        var texts = exception.Messages.Select(m => m.Text).ToList();
        Assert.IsTrue(texts.Any(t => t.Contains("PriceBaseQuantityUnitCode 'H87'", StringComparison.Ordinal)), string.Join(Environment.NewLine, texts));
        Assert.IsTrue(texts.Any(t => t.Contains("1 part(s) could not be built", StringComparison.Ordinal)), string.Join(Environment.NewLine, texts));
    }

    [TestMethod]
    public void LineAllowanceTaxCategoryIsNotNeeded()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice/good/Allowance-example.xml"));
        var line = invoice.InvoiceLine.First(l => l.AllowanceCharge.Count > 0);
        line.AllowanceCharge[0].TaxCategory.Clear();
        line.AllowanceCharge[0].TaxCategory.Add(new TaxCategoryType());
        var builder = new SkTdd110DocumentLineBuilder("EUR").InitFromInvoiceLine(line);
        var log = new TddBuildLog();
        Assert.IsTrue(builder.IsEveryRequiredFieldSet(log), string.Join(Environment.NewLine, log.Messages));
        Assert.IsNull(builder.Build()!.AllowanceCharge[0].TaxCategory.FirstOrDefault());
    }

    [TestMethod]
    public void FailedPartCanBeBuiltAgain()
    {
        var builder = Header().WithReportedTransaction(_ => { });
        Assert.IsNull(builder.Build());
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice/good/base-example.xml"));
        AssertValid(builder.WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow());
    }

    [TestMethod]
    public void FailedPartReplacedByHand()
    {
        var line = new SkTdd110DocumentLineBuilder("EUR") { Id = "1", Quantity = 1, QuantityUnit = "H87", LineExtensionAmount = 100, PriceAmount = 100 };
        line.WithItem(_ => { });
        Assert.IsFalse(line.IsEveryRequiredFieldSet());
        line.Item = new Xena.Ubl21.CommonAggregateComponents.ItemType { Name = new NameType("Good") };
        var log = new TddBuildLog();
        Assert.IsTrue(line.IsEveryRequiredFieldSet(log), string.Join(Environment.NewLine, log.Messages));
    }

    [TestMethod]
    public void TaxCurrencyEqualToDocumentCurrency()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice/good/base-example.xml"));
        invoice.TaxCurrencyCode = new TaxCurrencyCodeType(invoice.DocumentCurrencyCode!.Value!);
        var tdd = Header().WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow();
        var document = AssertValid(tdd);
        Assert.HasCount(1, document.TaxTotal);
        Assert.IsNull(document.TaxCurrencyCode);
    }

    [TestMethod]
    public void AllowanceChargeNeedsCurrency() =>
        Assert.ThrowsExactly<InvalidOperationException>(() => new SkTdd110ReportedTransactionBuilder(SkTddTaxDataTypeCode.Submit).AddAllowanceCharge(_ => { }));

    [TestMethod]
    public void SourceWithoutCurrencyIsLogged()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice/good/base-example.xml"));
        invoice.DocumentCurrencyCode = null;
        var builder = Header().WithReportedTransaction(t => t.InitFromInvoice(invoice));
        Assert.IsNull(builder.ReportedTransaction);
        CollectionAssert.Contains(builder.Log.Messages.Select(m => m.Text).ToList(), "Error in Peppol SK TDD 1.1.0 ReportedTransaction builder: DocumentCurrencyCode is missing");
    }

    [TestMethod]
    public void ReportedTransactionNeedsTypeAndCurrency()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => new SkTdd110Builder().WithReportedTransaction(_ => { }));
        Assert.ThrowsExactly<InvalidOperationException>(() => new SkTdd110ReportedTransactionBuilder(SkTddTaxDataTypeCode.Submit).AddDocumentLine(_ => { }));
        Assert.ThrowsExactly<InvalidOperationException>(() => new SkTdd110ReportedTransactionBuilder(SkTddTaxDataTypeCode.Submit).WithTaxTotalDocumentCurrency(_ => { }));
    }

    [TestMethod]
    public void MissingFields()
    {
        var log = new TddBuildLog();
        Assert.IsFalse(new SkTdd110Builder().IsEveryRequiredFieldSet(log));
        CollectionAssert.Contains(log.Messages.Select(m => m.Text).ToList(), "Error in Peppol SK TDD 1.1.0 builder: TaxAuthorityID is missing");

        var transaction = new SkTdd110ReportedTransactionBuilder(SkTddTaxDataTypeCode.Submit) { DocumentCurrencyCode = "EUR" };
        transaction.AddDocumentLine(l => l.Id = "1");
        Assert.IsEmpty(transaction.DocumentLines, "an incomplete line is left out");
        CollectionAssert.Contains(transaction.Log.Messages.Select(m => m.Text).ToList(), "Error in Peppol SK TDD 1.1.0 DocumentLine builder: Item is missing");
        Assert.IsFalse(transaction.IsEveryRequiredFieldSet(log));
        CollectionAssert.Contains(log.Messages.Select(m => m.Text).ToList(), "Error in Peppol SK TDD 1.1.0 ReportedTransaction builder: At least one DocumentLine is needed");
    }

    internal static IEnumerable<object[]> Files(string folder) =>
        Directory.GetFiles(Path.Combine(Phax, folder), "*.xml")
            .Select(f => Path.GetRelativePath(Phax, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .Select(f => new object[] { f });

    private static SkTdd110ReportedTransactionBuilder FromInvoiceFile(string name) =>
        new SkTdd110ReportedTransactionBuilder(SkTddTaxDataTypeCode.Submit)
            .InitFromInvoice(Ubl21Marshaller.Invoice().Read(Path.Combine(Phax, "invoice", "good", name)));

    private static SkTdd110Builder Header() => new()
    {
        TaxDataTypeCode = SkTddTaxDataTypeCode.Submit,
        DocumentScope = SkTddDocumentScope.Domestic,
        ReporterRole = SkTddReporterRole.Sender,
        ReportingParty = PeppolParticipantId.WithDefaultScheme("9915:c1id"),
        ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:c5id"),
        ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
        TaxAuthorityId = "XX",
    };

    private static void Minimal(SkTdd110ReportedTransactionBuilder t, string currency)
    {
        t.CustomizationId = "urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0";
        t.ProfileId = "urn:fdc:peppol.eu:2017:poacc:billing:01:1.0";
        t.Id = "invoice-1";
        t.IssueDate = new DateOnly(2025, 9, 20);
        t.DocumentTypeCode = "380";
        t.DocumentCurrencyCode = currency;
        t.SellerEndpointIdSchemeId = "9915";
        t.SellerEndpointId = "peppol-sk-1";
        t.BuyerName = "buyerComp";
    }

    private static void Line(SkTdd110DocumentLineBuilder l, string category, int? percentage)
    {
        l.Id = "1";
        l.Quantity = 10;
        l.QuantityUnit = "STK";
        l.LineExtensionAmount = 1200;
        l.PriceAmount = 120;
        l.WithItem(i =>
        {
            i.Name = "What";
            i.WithClassifiedTaxCategory(c =>
            {
                c.Id = category;
                c.Percentage = percentage;
                c.SetTaxSchemeVat();
            });
        });
    }

    private static ReportedDocumentType AssertValid(TaxDataType tdd)
    {
        var result = Rules.ValidateString(SkTdd10Marshaller.TaxData().WriteToString(tdd));
        Assert.IsTrue(result.IsValid, result + Environment.NewLine + string.Join(Environment.NewLine, result.SchemaErrors.Select(e => e.ToString()).Concat(result.Errors.Select(f => f.ToString()))));
        return tdd.ReportedTransaction[0].ReportedDocument!;
    }
}
