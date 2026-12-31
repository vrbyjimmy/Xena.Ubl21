using System.Xml;
using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Documents;

namespace Xena.Ubl21.Tests;

[TestClass]
public sealed class MarshallerTest
{
    private static readonly string InvoiceFile = Path.Combine(AppContext.BaseDirectory, "Resources", "oasis", "UBL-Invoice-2.1-Example.xml");

    [TestMethod]
    public void ReadsTypedValues()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(InvoiceFile);
        Assert.AreEqual("TOSL108", invoice.ID!.Value);
        Assert.AreEqual(new DateOnly(2009, 12, 15), invoice.IssueDate!.Value.Date);
        Assert.AreEqual("EUR", invoice.DocumentCurrencyCode!.Value);
        Assert.AreEqual("ISO 4217 Alpha", invoice.DocumentCurrencyCode.ListID);
        Assert.AreEqual(729m, invoice.LegalMonetaryTotal!.PayableAmount!.Value);
        Assert.AreEqual("EUR", invoice.LegalMonetaryTotal.PayableAmount.CurrencyID);
        Assert.AreEqual(5, invoice.InvoiceLine.Count);
        Assert.AreEqual("Salescompany ltd.", invoice.AccountingSupplierParty!.Party!.PartyName[0].Name!.Value);
    }

    [TestMethod]
    public void WritesTheNamespacesOnTheRoot()
    {
        var marshaller = Ubl21Marshaller.Invoice();
        var xml = marshaller.WriteToString(marshaller.Read(InvoiceFile));
        StringAssert.StartsWith(xml, "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<Invoice xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\" xmlns:cac=");
        var document = new XmlDocument();
        document.LoadXml(xml);
        var declarations = document.DocumentElement!.Attributes.Cast<XmlAttribute>().Where(a => a.Name.StartsWith("xmlns", StringComparison.Ordinal)).Select(a => a.Name);
        CollectionAssert.AreEqual(new[] { "xmlns", "xmlns:cac", "xmlns:cbc", "xmlns:ext" }, declarations.ToList());
        Assert.IsFalse(xml.Contains("xmlns:cbc", StringComparison.Ordinal) && xml.IndexOf("xmlns:cbc", 200, StringComparison.Ordinal) > 0, "cbc declared again below the root");
    }

    [TestMethod]
    public void OtherPrefixes()
    {
        var marshaller = Ubl21Marshaller.Invoice();
        marshaller.Namespaces.Clear();
        marshaller.Namespaces.Add(new("inv", "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"));
        marshaller.Indent = false;
        var xml = marshaller.WriteToString(marshaller.Read(InvoiceFile));
        StringAssert.Contains(xml, "<inv:Invoice xmlns:inv=");
        StringAssert.Contains(xml, "<cbc:ID xmlns:cbc=");
        Assert.AreEqual(marshaller.Read(InvoiceFile), marshaller.ReadString(xml));
    }

    [TestMethod]
    public void ValidationErrorsOnRead()
    {
        var xml = File.ReadAllText(InvoiceFile).Replace("<cbc:ID>TOSL108</cbc:ID>", "<cbc:ID>TOSL108</cbc:ID><cbc:Unknown>x</cbc:Unknown>", StringComparison.Ordinal);
        var e = Assert.ThrowsExactly<UblReadException>(() => Ubl21Marshaller.Invoice().ReadString(xml));
        Assert.IsTrue(e.Errors.Count > 0);
        Assert.IsTrue(e.Errors[0].LineNumber > 0);
        Assert.AreEqual(1, Ubl21Marshaller.Invoice().Validate(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xml))).Count(r => r.Severity == System.Xml.Schema.XmlSeverityType.Error));
    }

    [TestMethod]
    public void UnknownElementWithoutSchema()
    {
        var xml = File.ReadAllText(InvoiceFile).Replace("<cbc:ID>TOSL108</cbc:ID>", "<cbc:ID>TOSL108</cbc:ID><cbc:Unknown>x</cbc:Unknown>", StringComparison.Ordinal);
        var e = Assert.ThrowsExactly<UblReadException>(() => new UblMarshaller<InvoiceType>(Ubl21DocumentTypes.Invoice, Ubl21Schemas.Instance) { UseSchema = false }.ReadString(xml));
        StringAssert.Contains(e.Message, "Unknown");
        StringAssert.Contains(e.Message, "line");
    }

    [TestMethod]
    public void WrongRoot()
    {
        var e = Assert.ThrowsExactly<UblReadException>(() => Ubl21Marshaller.CreditNote().Read(InvoiceFile));
        StringAssert.Contains(e.Message, "Invoice");
        Assert.AreEqual(1, Ubl21Marshaller.CreditNote().Validate(InvoiceFile).Count(r => r.Message.Contains("root element", StringComparison.Ordinal)));
    }

    [TestMethod]
    public void NotXml() =>
        Assert.ThrowsExactly<UblReadException>(() => Ubl21Marshaller.Invoice().ReadString("<Invoice"));

    [TestMethod]
    public void InvalidValue()
    {
        var xml = File.ReadAllText(InvoiceFile).Replace("<cbc:IssueDate>2009-12-15</cbc:IssueDate>", "<cbc:IssueDate>15.12.2009</cbc:IssueDate>", StringComparison.Ordinal);
        var e = Assert.ThrowsExactly<UblReadException>(() => Ubl21Marshaller.Invoice().ReadString(xml));
        Assert.IsTrue(e.Errors.Count > 0, "the errors of the validation are kept");
        Assert.IsTrue(e.Errors[0].LineNumber > 0);
        var amount = File.ReadAllText(InvoiceFile).Replace(">729</cbc:PayableAmount>", ">abc</cbc:PayableAmount>", StringComparison.Ordinal);
        Assert.IsTrue(Assert.ThrowsExactly<UblReadException>(() => Ubl21Marshaller.Invoice().ReadString(amount)).Errors.Count > 0);
        Assert.ThrowsExactly<UblReadException>(() => new UblMarshaller<InvoiceType>(Ubl21DocumentTypes.Invoice, Ubl21Schemas.Instance) { UseSchema = false }.ReadString(xml));
    }

    [TestMethod]
    public void InvalidDocumentIsNotWritten()
    {
        var invoice = new InvoiceType { ID = "1" };
        var marshaller = Ubl21Marshaller.Invoice();
        var e = Assert.ThrowsExactly<UblWriteException>(() => marshaller.WriteToString(invoice));
        Assert.IsTrue(e.Errors.Count > 0);
        Assert.IsTrue(marshaller.Validate(invoice).Count > 0);

        marshaller.UseSchema = false;
        StringAssert.Contains(marshaller.WriteToString(invoice), "<cbc:ID>1</cbc:ID>");
    }

    [TestMethod]
    public void WritesToEveryTarget()
    {
        var marshaller = Ubl21Marshaller.Invoice();
        var invoice = marshaller.Read(InvoiceFile);
        var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".xml");
        try
        {
            marshaller.Write(invoice, path);
            Assert.AreEqual(invoice, marshaller.Read(path));
        }
        finally
        {
            File.Delete(path);
        }

        var document = marshaller.WriteToDocument(invoice);
        Assert.AreEqual(invoice, marshaller.Read(document));
        Assert.AreEqual(invoice, marshaller.Read(document.DocumentElement!));
        Assert.AreEqual(0, marshaller.Validate(document).Count);

        var text = new StringWriter();
        marshaller.Write(invoice, text);
        Assert.AreEqual(invoice, marshaller.Read(new StringReader(text.ToString())));

        var element = new StringWriter();
        using (var writer = XmlWriter.Create(element, new XmlWriterSettings { OmitXmlDeclaration = true }))
        {
            marshaller.Write(invoice, writer);
        }

        Assert.AreEqual(invoice, marshaller.ReadString(element.ToString()));
    }

    [TestMethod]
    public void Encoding()
    {
        var marshaller = Ubl21Marshaller.Invoice();
        marshaller.Encoding = System.Text.Encoding.Latin1;
        var bytes = marshaller.WriteToBytes(marshaller.Read(InvoiceFile));
        StringAssert.StartsWith(System.Text.Encoding.Latin1.GetString(bytes), "<?xml version=\"1.0\" encoding=\"iso-8859-1\"?>");
        Assert.AreEqual(marshaller.Read(InvoiceFile), marshaller.Read(bytes));
    }

    [TestMethod]
    public void ReadAnyFindsTheDocument()
    {
        Assert.IsInstanceOfType<InvoiceType>(Ubl21Marshaller.ReadAny(InvoiceFile));
        Assert.ThrowsExactly<UblReadException>(() => Ubl21Marshaller.ReadAny(new MemoryStream("<a/>"u8.ToArray())));
        Assert.ThrowsExactly<ArgumentException>(() => Ubl21Marshaller.WriteAny(new IDType("x"), new MemoryStream()));
    }

    [TestMethod]
    public void DocumentTypes()
    {
        Assert.AreEqual(65, Ubl21DocumentTypes.All.Count);
        Assert.AreSame(Ubl21DocumentTypes.Invoice, Ubl21DocumentTypes.FromRootElement("Invoice", "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2"));
        Assert.AreSame(Ubl21DocumentTypes.Order, Ubl21DocumentTypes.FromImplementationType(typeof(OrderType)));
        Assert.IsNull(Ubl21DocumentTypes.FromRootElement("Invoice", "urn:other"));
        Assert.AreEqual("xena-schema://ubl21/maindoc/UBL-Invoice-2.1.xsd", Ubl21DocumentTypes.Invoice.Schema.AbsoluteUri);
        foreach (var type in Ubl21DocumentTypes.All)
        {
            Assert.AreEqual(type.ImplementationType, type.CreateInstance().GetType());
        }
    }

    [TestMethod]
    public void EverySchemaCompiles()
    {
        foreach (var type in Ubl21DocumentTypes.All)
        {
            Assert.IsTrue(Ubl21Schemas.Instance.GetSchemaSet(type.Schema).IsCompiled, type.LocalName);
        }

        Assert.IsTrue(Ubl21Schemas.Instance.GetSchemaSet(Ubl21Schemas.CommonSignatureComponents).IsCompiled);
        Assert.AreSame(Ubl21Schemas.Instance.GetSchemaSet(Ubl21DocumentTypes.Invoice.Schema), Ubl21Marshaller.Invoice().Schemas);
        Assert.ThrowsExactly<FileNotFoundException>(() => Ubl21Schemas.Instance.OpenSchema(Ubl21Schemas.SchemaUri("common/missing.xsd")));
    }

    [TestMethod]
    public void CloneIsDeep()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(InvoiceFile);
        var copy = invoice.Clone();
        Assert.AreEqual(invoice, copy);
        copy.InvoiceLine[0].ID!.Value = "changed";
        copy.AdditionalDocumentReference[1].Attachment!.EmbeddedDocumentBinaryObject!.Value[0] ^= 0xFF;
        Assert.AreNotEqual(invoice, copy);
        Assert.AreEqual("1", invoice.InvoiceLine[0].ID!.Value);
        Assert.AreNotEqual(copy.AdditionalDocumentReference[1].Attachment!.EmbeddedDocumentBinaryObject!.Value[0], invoice.AdditionalDocumentReference[1].Attachment!.EmbeddedDocumentBinaryObject!.Value[0]);
    }

    [TestMethod]
    public void ImplicitConversions()
    {
        var line = new InvoiceLineType
        {
            ID = "1",
            InvoicedQuantity = new InvoicedQuantityType(2.5m) { UnitCode = "C62" },
            LineExtensionAmount = new LineExtensionAmountType(10m) { CurrencyID = "EUR" },
            Item = new ItemType { Name = "Pen" },
        };
        line.Note.Add("a note");
        Assert.AreEqual("1", line.ID.Value);
        Assert.AreEqual("a note", line.Note[0].Value);
        IDType? none = (string?)null;
        Assert.IsNull(none);
        Assert.AreEqual(new IDType("1"), line.ID);
        Assert.AreNotEqual(new IDType("1"), new IDType("1") { SchemeID = "x" });
        Assert.AreNotEqual<UblObject>(new IDType("1"), new NameType("1"));
    }
}
