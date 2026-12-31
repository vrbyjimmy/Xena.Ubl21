using System.Xml.Schema;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Om;
using Xena.Ubl21.Tdd.Sk;
using Xena.Ubl21.Tdd.Uae;
using Xena.Ubl21.Tdd.Vida;

namespace Xena.Ubl21.Tests;

/// <summary>The rule sets, schemas and code lists of the Peppol Tax Data Documents.</summary>
[TestClass]
public sealed class TddRulesTest
{
    private static readonly string Resources = Path.Combine(AppContext.BaseDirectory, "Resources");

    [TestMethod]
    public void EveryRuleFileIsEmbeddedAndCompiles()
    {
        foreach (var ruleSet in TddFilesTest.AllRuleSets())
        {
            Assert.AreEqual(ruleSet.Files.Count, ruleSet.Schematrons.Count, ruleSet.Id);
            foreach (var file in ruleSet.Files)
            {
                using var stream = ruleSet.OpenFile(file);
                Assert.IsTrue(stream.Length > 1000, file);
            }

            Assert.IsTrue(ruleSet.SchemaProvider.GetSchemaSet([.. ruleSet.DocumentType.Schemas]).IsCompiled, ruleSet.Id);
        }
    }

    [TestMethod]
    public void IdsAreUniqueAndFound()
    {
        var all = TddFilesTest.AllRuleSets().ToList();
        Assert.AreEqual(all.Count, all.Select(r => r.Id).Distinct().Count());
        Assert.AreSame(ViDATddRules.V110, ViDATddRules.Get("vida-1.1.0"));
        Assert.AreSame(SkTddRules.V110, SkTddRules.Get("sk-1.1.0"));
        Assert.AreSame(OmTddRules.V102, OmTddRules.Get("om-1.0.2"));
        Assert.AreSame(UaeTddRules.V105, UaeTddRules.Get("uae-1.0.5"));
        Assert.IsNull(UaeTddRules.Get("uae-9.9.9"));
        Assert.ThrowsExactly<ArgumentException>(() => UaeTddRules.V105.OpenFile("nothing.sch"));
    }

    [TestMethod]
    public void InForce()
    {
        Assert.AreSame(ViDATddRules.V110, ViDATddRules.InForce(new DateOnly(2026, 12, 31)));
        Assert.AreSame(SkTddRules.V110, SkTddRules.InForce(new DateOnly(2026, 12, 31)));
        Assert.AreSame(UaeTddRules.V105, UaeTddRules.InForce(new DateOnly(2026, 12, 31)));

        // Oman 1.0.2 is mandatory from 1 February 2027
        Assert.AreSame(OmTddRules.V101, OmTddRules.InForce(new DateOnly(2027, 1, 31)));
        Assert.AreSame(OmTddRules.V102, OmTddRules.InForce(new DateOnly(2027, 2, 1)));
        Assert.IsNull(TddRuleSet.InForce([], new DateOnly(2027, 2, 1)));
        Assert.IsTrue(UaeTddRules.V104.ToString().Contains("uae-1.0.4", StringComparison.Ordinal));
    }

    [TestMethod]
    public void ADocumentOfTheOtherViDAVersionIsRefusedByTheSchema()
    {
        // A TDD 1.0.0 has no TransmissionUUID, which TDD 1.1.0 requires
        var file = Path.Combine(Resources, "tdd/vida/phax/tdd/1.0.0/good/base-example.xml");
        var result = ViDATddRules.V110.Validate(file);
        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.SchemaErrors.Any(e => e.Severity == XmlSeverityType.Error));
        Assert.AreEqual(0, result.SchematronResults.Count);
        Assert.IsTrue(ViDATddRules.V100.Validate(file).IsValid);
    }

    [TestMethod]
    public void ValidatesADocumentMadeInCode()
    {
        var tdd = SkTdd10Marshaller.TaxData().Read(Path.Combine(Resources, "tdd/sk/phax/tdd/1.1.0/good/base-example.xml"));
        Assert.IsTrue(SkTddRules.V110.Validate(tdd).IsValid);

        tdd.ReporterRole = "C9";
        var result = SkTddRules.V110.Validate(tdd);
        Assert.IsFalse(result.IsValid);
        Assert.IsTrue(result.Errors.Any(), result.ToString());

        Assert.ThrowsExactly<ArgumentException>(() => UaeTddRules.V105.Validate(tdd));
    }

    [TestMethod]
    public async Task ValidatesAsync()
    {
        await using var stream = File.OpenRead(Path.Combine(Resources, "tdd/om/rules/1.0.2/simple.xml"));
        var result = await OmTddRules.V102.ValidateAsync(stream);
        Assert.IsTrue(result.IsValid, result.ToString());
        Assert.AreEqual(1, result.SchematronResults.Count);
        Assert.AreEqual(0, result.Warnings.Count());
    }

    [TestMethod]
    public void Codes()
    {
        Assert.AreEqual("C2", ViDATddReporterRole.Sender.Code());
        Assert.AreEqual(ViDATddDocumentScope.IntraCommunity, ViDATddCodes.DocumentScopeOf("IC"));
        Assert.AreEqual(ViDATddTaxDataTypeCode.Disregard, ViDATddCodes.TaxDataTypeCodeOf("D"));
        Assert.AreEqual("INTL", SkTddDocumentScope.International.Code());
        Assert.AreEqual(SkTddReporterRole.Receiver, SkTddCodes.ReporterRoleOf("C3"));
        Assert.AreEqual("R", SkTddTaxDataTypeCode.Resubmit.Code());
        Assert.AreEqual("02", OmTddReporterRole.Receiver.Code());
        Assert.AreEqual(OmTddDocumentScope.InternationalNonPeppol, OmTddCodes.DocumentScopeOf("INP"));
        Assert.AreEqual(OmTddDocumentTypeCode.Submit, OmTddCodes.DocumentTypeCodeOf("S"));
        Assert.AreEqual("W", UaeTddDocumentTypeCode.Withdraw.Code());
        Assert.AreEqual(UaeTddDocumentScope.InternationalPeppol, UaeTddCodes.DocumentScopeOf("IP"));
        Assert.AreEqual(UaeTddReporterRole.Sender, UaeTddCodes.ReporterRoleOf("01"));
        Assert.IsNull(UaeTddCodes.DocumentTypeCodeOf("X"));
        Assert.IsNull(ViDATddCodes.ReporterRoleOf(null));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ((UaeTddReporterRole)9).Code());
    }

    [TestMethod]
    public void DocumentTypesImportTheUblSchemas()
    {
        var type = UaeTdd10DocumentTypes.TaxData;
        Assert.AreEqual("xena-schema://tdd-uae/peppol-tdd-1.0.0.xsd", type.Schema.AbsoluteUri);
        Assert.AreEqual(2, type.Imports.Count);
        Assert.AreEqual(3, type.Schemas.Count);
        Assert.AreSame(type.Schema, type.Schemas[^1]);
        Assert.AreEqual(0, Ubl21DocumentTypes.Invoice.Imports.Count);
        Assert.AreEqual("xena-schema://tdd-sk/Peppol-Slovak%20Republic-TDD.xsd", SkTdd10DocumentTypes.TaxData.Schema.AbsoluteUri);
    }

    [TestMethod]
    public void ValidateStringIgnoresTheDeclaredEncoding()
    {
        var xml = File.ReadAllText(Path.Combine(Resources, "tdd/om/rules/1.0.2/simple.xml"));
        xml = System.Text.RegularExpressions.Regex.Replace(xml, "^<\\?xml[^>]*\\?>", "<?xml version=\"1.0\" encoding=\"UTF-16\"?>");
        StringAssert.StartsWith(xml, "<?xml version=\"1.0\" encoding=\"UTF-16\"?>");
        Assert.IsTrue(OmTddRules.V102.ValidateString(xml).IsValid);
    }
}
