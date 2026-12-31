namespace Xena.Ubl21.Tdd.Sk;

/// <summary>
/// The official validation artefacts of the Peppol Slovak Republic Tax Data Document: the XML schema and the Schematron rules of each published version,
/// embedded unchanged. Validate with <see cref="TddRuleSet.Validate(Stream, Xena.Schematron.SchematronValidationOptions?, CancellationToken)"/>
/// of a rule set, or with <see cref="InForce"/> for the rules in force on a day.
/// </summary>
public static class SkTddRules
{
    /// <summary>The name of the rule sets.</summary>
    public const string Name = "Peppol Slovak Republic Tax Data Document";

    private const string ResourcePrefix = "Xena.Ubl21.Tdd.Sk.Rules/";

    /// <summary>The rules 1.0.0 (3 Schematron files). Deprecated: a newer version replaces it; kept to validate older documents.</summary>
    public static TddRuleSet V100 { get; } = new(
        "sk-1.0.0", Name, "1.0.0", SkTdd10DocumentTypes.TaxData, SkTddSchemas.Instance, typeof(SkTddRules).Assembly, ResourcePrefix,
        ["1.0.0/CEN-EN16931-UBL.sch", "1.0.0/PEPPOL-EN16931-UBL.sch", "1.0.0/Peppol-Slovak Republic-TDD.sch"], null, true);

    /// <summary>The rules 1.1.0 (3 Schematron files).</summary>
    public static TddRuleSet V110 { get; } = new(
        "sk-1.1.0", Name, "1.1.0", SkTdd10DocumentTypes.TaxData, SkTddSchemas.Instance, typeof(SkTddRules).Assembly, ResourcePrefix,
        ["1.1.0/CEN-EN16931-UBL.sch", "1.1.0/PEPPOL-EN16931-UBL.sch", "1.1.0/Peppol-Slovak Republic-TDD.sch"], null, false);

    /// <summary>Every rule set, the oldest version first.</summary>
    public static IReadOnlyList<TddRuleSet> All { get; } = [V100, V110];

    /// <summary>The rule set of an id (as <c>sk-1.1.0</c>); <c>null</c> if there is none.</summary>
    public static TddRuleSet? Get(string id) => All.FirstOrDefault(r => r.Id == id);

    /// <summary>The rule set in force on a day (today if not given), see <see cref="TddRuleSet.InForce"/>.</summary>
    public static TddRuleSet InForce(DateOnly? on = null) =>
        TddRuleSet.InForce(All, on ?? DateOnly.FromDateTime(DateTime.Today))!;
}
