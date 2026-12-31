using System.Xml;
using Xena.Ubl21.Tdd;
using Xena.Ubl21.Tdd.Om;
using Xena.Ubl21.Tdd.Sk;
using Xena.Ubl21.Tdd.Uae;
using Xena.Ubl21.Tdd.Vida;

namespace Xena.Ubl21.Tests;

/// <summary>
/// The Tax Data Documents of the test files of phax (Resources/tdd/&lt;kind&gt;/phax) and of phive-rules
/// (Resources/tdd/&lt;kind&gt;/rules/&lt;version&gt;): each is read, written and compared with the original, and validated by the rules of
/// its version (good files without an error, bad files with the error their name gives).
/// </summary>
[TestClass]
public sealed class TddFilesTest
{
    private static readonly string Resources = Path.Combine(AppContext.BaseDirectory, "Resources");

    private static readonly string[] TaxDataNamespaces =
    [
        "urn:peppol:schema:vida-taxdata:1.0",
        "urn:peppol:schema:sk-taxdata:1.0",
        "urn:peppol:schema:om-taxdata:1.0",
        "urn:peppol:schema:taxdata:1.0",
    ];

    public static IEnumerable<object[]> TaxDataFiles() =>
        Directory.GetFiles(Path.Combine(Resources, "tdd"), "*.xml", SearchOption.AllDirectories)
            .Where(f => IsTaxData(f))
            .Select(f => Path.GetRelativePath(Resources, f).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .Select(f => new object[] { f });

    /// <summary>The files and the rule set each is validated by.</summary>
    public static IEnumerable<object[]> ValidatedFiles()
    {
        foreach (var (folder, ruleSet) in new (string, TddRuleSet)[]
        {
            ("tdd/vida/phax/tdd/1.0.0/good", ViDATddRules.V100),
            ("tdd/vida/phax/tdd/1.1.0/good", ViDATddRules.V110),
            ("tdd/vida/rules/1.0.0", ViDATddRules.V100),
            ("tdd/vida/rules/1.1.0", ViDATddRules.V110),
            ("tdd/sk/phax/tdd/1.0.0/good", SkTddRules.V100),
            ("tdd/sk/phax/tdd/1.1.0/good", SkTddRules.V110),
            ("tdd/sk/phax/tdd/1.1.0/bad", SkTddRules.V110),
            ("tdd/sk/rules/1.0.0", SkTddRules.V100),
            ("tdd/sk/rules/1.1.0", SkTddRules.V110),
            ("tdd/om/phax/tdd/10/good", OmTddRules.V101),
            ("tdd/om/rules/1.0.0", OmTddRules.V100),
            ("tdd/om/rules/1.0.1", OmTddRules.V101),
            ("tdd/om/rules/1.0.2", OmTddRules.V102),
            ("tdd/uae/phax/tdd/10/good", UaeTddRules.V105),
            ("tdd/uae/phax/tdd/10/bad-sch", UaeTddRules.V105),
            ("tdd/uae/rules/1.0.0", UaeTddRules.V100),
            ("tdd/uae/rules/1.0.1", UaeTddRules.V101),
            ("tdd/uae/rules/1.0.2", UaeTddRules.V102),
            ("tdd/uae/rules/1.0.3", UaeTddRules.V103),
            ("tdd/uae/rules/1.0.4", UaeTddRules.V104),
            ("tdd/uae/rules/1.0.5", UaeTddRules.V105),
        })
        {
            foreach (var file in Directory.GetFiles(Path.Combine(Resources, folder), "*.xml").Order(StringComparer.Ordinal))
            {
                if (!IsXsdInvalidExample(file))
                {
                    yield return [Path.GetRelativePath(Resources, file).Replace('\\', '/'), ruleSet.Id];
                }
            }
        }
    }

    [TestMethod]
    [DynamicData(nameof(TaxDataFiles))]
    public void RoundTrip(string file)
    {
        var path = Path.Combine(Resources, file);
        var type = DocumentTypeOf(file, path);
        var provider = ProviderOf(type);
        if (IsXsdInvalidExample(path))
        {
            // The "WithoutTaxes" examples of the specifications have a cac:TaxTotal without its required cbc:TaxAmount
            Assert.IsTrue(type.Validate(File.OpenRead(path), provider).Any(e => e.Severity == System.Xml.Schema.XmlSeverityType.Error), file);
            return;
        }

        UblObject document;
        using (var stream = File.OpenRead(path))
        {
            document = type.Read(stream, provider);
        }

        var written = new MemoryStream();
        type.Write(document, written, provider);

        var original = new XmlDocument();
        original.Load(path);
        var rewritten = new XmlDocument();
        rewritten.Load(new MemoryStream(written.ToArray()));
        XmlAssert.AreEquivalent(original.DocumentElement!, rewritten.DocumentElement!);

        written.Position = 0;
        var again = type.Read(written, provider);
        Assert.AreEqual(document, again);
        Assert.AreEqual(document.GetHashCode(), again.GetHashCode());
        Assert.AreEqual(document, document.CloneObject());
    }

    [TestMethod]
    [DynamicData(nameof(ValidatedFiles))]
    public void Validate(string file, string ruleSetId)
    {
        var ruleSet = AllRuleSets().Single(r => r.Id == ruleSetId);
        var result = ruleSet.Validate(Path.Combine(Resources, file));
        var name = Path.GetFileNameWithoutExtension(file);
        if (!name.StartsWith("bad-", StringComparison.Ordinal))
        {
            Assert.IsTrue(result.IsValid, $"{ruleSetId} {file}: {string.Join(Environment.NewLine, result.SchemaErrors.Select(e => e.ToString()).Concat(result.Errors.Select(e => e.ToString())))}");
            return;
        }

        // bad-<rule id>.xml (as bad-ibr-tdd-36.xml); a second file of the same rule has a suffix (bad-ibr-tdd-30-1.xml)
        Assert.IsFalse(result.IsValid, file);
        var ids = result.Errors.Select(e => e.Id?.ToLowerInvariant()).ToHashSet();
        var expected = name["bad-".Length..];
        var withoutSuffix = System.Text.RegularExpressions.Regex.Replace(expected, "-[0-9]+$", string.Empty);
        Assert.IsTrue(ids.Contains(expected) || ids.Contains(withoutSuffix), $"{file}: {string.Join(", ", ids)}");
    }

    internal static IEnumerable<TddRuleSet> AllRuleSets() =>
        ViDATddRules.All.Concat(SkTddRules.All).Concat(OmTddRules.All).Concat(UaeTddRules.All);

    private static bool IsXsdInvalidExample(string path) => Path.GetFileName(path).Contains("WithoutTaxes", StringComparison.Ordinal);

    private static bool IsTaxData(string path)
    {
        using var stream = File.OpenRead(path);
        var root = UblDocumentType.ReadRootElement(stream);
        return root.Name == "TaxData" && TaxDataNamespaces.Contains(root.Namespace);
    }

    private static UblDocumentType DocumentTypeOf(string file, string path)
    {
        using var stream = File.OpenRead(path);
        var root = UblDocumentType.ReadRootElement(stream);
        return root.Namespace switch
        {
            "urn:peppol:schema:vida-taxdata:1.0" => file.Contains("/1.0.0/", StringComparison.Ordinal) ? ViDATdd100DocumentTypes.TaxData : ViDATdd110DocumentTypes.TaxData,
            "urn:peppol:schema:sk-taxdata:1.0" => SkTdd10DocumentTypes.TaxData,
            "urn:peppol:schema:om-taxdata:1.0" => OmTdd10DocumentTypes.TaxData,
            _ => UaeTdd10DocumentTypes.TaxData,
        };
    }

    private static UblSchemaProvider ProviderOf(UblDocumentType type) => AllRuleSets().First(r => r.DocumentType == type).SchemaProvider;
}
