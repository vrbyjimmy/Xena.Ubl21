using Xena.Ubl21.Examples;

namespace Xena.Ubl21.Tests;

/// <summary>Runs the examples of the README.</summary>
[TestClass]
public sealed class ExamplesTest
{
    [TestMethod]
    public void ReadInvoice() =>
        Assert.AreEqual("Invoice TOSL108 of 2009-12-15: 729 EUR, 5 lines", Examples.Examples.ReadInvoice(Examples.Examples.ExampleInvoice));

    [TestMethod]
    public void CreateInvoiceFromScratch()
    {
        var xml = Examples.Examples.CreateInvoiceFromScratch();
        StringAssert.Contains(xml, "<cbc:ID>Dummy Invoice number</cbc:ID>");
        Assert.AreEqual(0, Examples.Examples.Validate(xml).Count);
    }

    [TestMethod]
    public void CreateInvoiceWithExtension()
    {
        var xml = Examples.Examples.CreateInvoiceWithExtension();
        StringAssert.Contains(xml, "<aife:CategoryCode>XX</aife:CategoryCode>");
        StringAssert.Contains(xml, "xmlns:aife=\"urn:AIFE:Facture:Extension\"");
        Assert.AreEqual(0, Examples.Examples.Validate(xml).Count);
    }

    [TestMethod]
    public void Validate() =>
        Assert.IsTrue(Examples.Examples.Validate("<Invoice xmlns=\"urn:oasis:names:specification:ubl:schema:xsd:Invoice-2\"/>").Count > 0);

    [TestMethod]
    public void ReadAnyDocument() =>
        Assert.AreEqual("an invoice TOSL108", Examples.Examples.ReadAnyDocument(Examples.Examples.ExampleInvoice));

    [TestMethod]
    public void InvoiceToCreditNote()
    {
        var creditNote = Examples.Examples.InvoiceToCreditNote(Examples.Examples.ExampleInvoice);
        Assert.AreEqual(0, Ubl21Marshaller.CreditNote().Validate(creditNote).Count);
    }

    [TestMethod]
    public void CodeLists() => StringAssert.StartsWith(Examples.Examples.CodeLists(), "Czech Koruna; kilogram (kg); ");

    [TestMethod]
    public void ProgramRuns()
    {
        var output = new StringWriter();
        var previous = Console.Out;
        Console.SetOut(output);
        try
        {
            typeof(Examples.Examples).Assembly.EntryPoint!.Invoke(null, [Array.Empty<string>()]);
        }
        finally
        {
            Console.SetOut(previous);
        }

        StringAssert.Contains(output.ToString(), "Invoice TOSL108");
    }

    [TestMethod]
    public void ReadViDATdd() =>
        Assert.AreEqual(
            "TDD 123e4567-e89b-12d3-a456-426614174000 by the Sender: document INV-2025-0046 of 2025-02-10, 2 lines",
            Examples.TddExamples.ReadViDATdd(Examples.TddExamples.ExampleViDATdd));

    [TestMethod]
    public void ValidateViDATdd() =>
        Assert.AreEqual("vida-1.1.0: valid", Examples.TddExamples.ValidateViDATdd(Examples.TddExamples.ExampleViDATdd));

    [TestMethod]
    public void CreateUaeTdd()
    {
        var xml = Examples.TddExamples.CreateUaeTdd(Examples.Examples.ExampleInvoice);
        StringAssert.Contains(xml, "<DocumentScope>D</DocumentScope>");
        Assert.IsTrue(Xena.Ubl21.Tdd.Uae.UaeTddRules.V105.ValidateString(xml).IsValid);
    }

    [TestMethod]
    public void BuildViDATdd() =>
        Assert.AreEqual(
            "valid ViDA TDD of NW-HP-001 - AT-DK, UUID a5bcb919-b2b9-535c-9c19-60a869f7615d",
            Examples.TddExamples.BuildViDATdd(Examples.TddExamples.ExampleViDASourceInvoice));

    [TestMethod]
    public void BuildSkTdd()
    {
        var xml = Examples.TddExamples.BuildSkTdd(Examples.TddExamples.ExampleSkSourceInvoice);
        StringAssert.Contains(xml, "<cbc:CustomizationID>urn:peppol:taxdata:sk-1</cbc:CustomizationID>");
        Assert.IsTrue(Xena.Ubl21.Tdd.Sk.SkTddRules.V110.ValidateString(xml).IsValid);
    }

    [TestMethod]
    public void BuildUaeTdd() =>
        Assert.AreEqual("uae-1.0.5: valid", Examples.TddExamples.BuildUaeTdd(Examples.TddExamples.ExampleUaeSourceInvoice));
}
