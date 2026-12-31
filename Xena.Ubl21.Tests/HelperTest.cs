using Xena.Ubl21.Documents;
using Xena.Ubl21.Helpers;

namespace Xena.Ubl21.Tests;

[TestClass]
public sealed class HelperTest
{
    private static readonly string Resources = Path.Combine(AppContext.BaseDirectory, "Resources", "oasis");

    [TestMethod]
    public void InvoiceToCreditNote()
    {
        var invoice = Ubl21Marshaller.Invoice().Read(Path.Combine(Resources, "UBL-Invoice-2.1-Example.xml"));
        var creditNote = Ubl21InvoiceHelper.CloneToCreditNote(invoice);
        Assert.AreEqual(invoice.ID, creditNote.ID);
        Assert.AreEqual(invoice.InvoiceLine.Count, creditNote.CreditNoteLine.Count);
        Assert.AreEqual(invoice.InvoiceLine[0].InvoicedQuantity!.Value, creditNote.CreditNoteLine[0].CreditedQuantity!.Value);
        Assert.AreEqual(invoice.InvoiceLine[0].InvoicedQuantity!.UnitCode, creditNote.CreditNoteLine[0].CreditedQuantity!.UnitCode);
        Assert.AreEqual(invoice.LegalMonetaryTotal, creditNote.LegalMonetaryTotal);
        Assert.AreNotSame(invoice.LegalMonetaryTotal, creditNote.LegalMonetaryTotal);
        Assert.AreEqual(0, Ubl21Marshaller.CreditNote().Validate(creditNote).Count);

        var back = Ubl21CreditNoteHelper.CloneToInvoice(creditNote);
        CollectionAssert.AreEqual(invoice.InvoiceLine, back.InvoiceLine);
        Assert.AreEqual(0, Ubl21Marshaller.Invoice().Validate(back).Count);
    }

    [TestMethod]
    public void Lines()
    {
        var creditNote = Ubl21Marshaller.CreditNote().Read(Path.Combine(Resources, "UBL-CreditNote-2.1-Example.xml"));
        var line = Ubl21CreditNoteHelper.CloneToInvoiceLine(creditNote.CreditNoteLine[0]);
        Assert.AreEqual(creditNote.CreditNoteLine[0].CreditedQuantity!.Value, line.InvoicedQuantity!.Value);
        Assert.AreEqual(creditNote.CreditNoteLine[0], Ubl21InvoiceHelper.CloneToCreditNoteLine(line));
    }
}
