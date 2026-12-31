using Xena.Ubl21.CodeLists;

namespace Xena.Ubl21.Tests;

[TestClass]
public sealed class CodeListsTest
{
    [TestMethod]
    public void EveryListLoads()
    {
        Assert.AreEqual(55, Ubl21CodeLists.All.Count);
        foreach (var list in Ubl21CodeLists.All)
        {
            Assert.IsTrue(list.Entries.Count > 0, list.Info.ShortName);
            Assert.AreEqual("code", list.Columns.First(c => c == "code"));
            Assert.IsTrue(list.Entries.All(e => e.Code.Length > 0), list.Info.ShortName);
        }
    }

    [TestMethod]
    public void Currency()
    {
        Assert.AreEqual("EUR", CurrencyCode.EUR.GetCode());
        Assert.AreEqual("Euro", CurrencyCode.EUR.GetName());
        Assert.AreEqual(CurrencyCode.CZK, CurrencyCodes.FromCodeOrNull("CZK"));
        Assert.IsNull(CurrencyCodes.FromCodeOrNull("XXX1"));
        Assert.IsNull(CurrencyCodes.FromCodeOrNull(null));
        Assert.AreEqual("CurrencyCode", CurrencyCodes.List.Info.ShortName);
        Assert.AreEqual("5", CurrencyCodes.List.Info.AgencyId);
        Assert.IsTrue(Ubl21CodeLists.CurrencyCode.Contains("USD"));
    }

    [TestMethod]
    public void EveryEnumValueHasItsCode()
    {
        foreach (var value in Enum.GetValues<UnitOfMeasureCode>())
        {
            Assert.AreEqual(value, UnitOfMeasureCodes.FromCodeOrNull(value.GetCode()));
        }

        foreach (var value in Enum.GetValues<LanguageCode>())
        {
            Assert.AreEqual(value, LanguageCodes.FromCodeOrNull(value.GetCode()));
        }

        Assert.AreEqual(Ubl21CodeLists.UnitOfMeasureCode.Entries.Select(e => e.Code).Distinct().Count(), Enum.GetValues<UnitOfMeasureCode>().Length);
    }

    [TestMethod]
    public void OtherColumns()
    {
        var unit = Ubl21CodeLists.UnitOfMeasureCode.Find("KGM")!;
        Assert.AreEqual("kilogram", unit.Name);
        Assert.AreEqual("kg", unit["symbol"]);
        Assert.IsNull(unit["no such column"]);
        Assert.AreEqual("application/pdf", BinaryObjectMimeCode.application_pdf.GetCode());
        Assert.AreEqual("is", LanguageCode.@is.GetCode());
        Assert.AreEqual("1", WeekDayCode._1.GetCode());
        Assert.AreEqual("Monday", WeekDayCode._1.GetName());
    }

    [TestMethod]
    public void PortCodes()
    {
        Assert.AreEqual(88505, Ubl21CodeLists.PortCode.Entries.Count);
        Assert.AreEqual("Praha", Ubl21CodeLists.PortCode.Find("CZPRG")!.Name);
        Assert.AreEqual(8815, Ubl21CodeLists.PortCodesOf(PortFunction.Air).Count());
        Assert.AreEqual(61069, Ubl21CodeLists.PortCodesOf(PortFunction.Road).Count());
        Assert.AreEqual(441, Ubl21CodeLists.PortCodesOf(PortFunction.Border).Count());
    }
}
