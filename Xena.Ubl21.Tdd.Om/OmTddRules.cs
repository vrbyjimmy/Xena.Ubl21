namespace Xena.Ubl21.Tdd.Om;

/// <summary>
/// The official validation artefacts of the Peppol Oman Tax Data Document: the XML schema and the Schematron rules of each published version,
/// embedded unchanged. Validate with <see cref="TddRuleSet.Validate(Stream, Xena.Schematron.SchematronValidationOptions?, CancellationToken)"/>
/// of a rule set, or with <see cref="InForce"/> for the rules in force on a day.
/// </summary>
public static class OmTddRules
{
    /// <summary>The name of the rule sets.</summary>
    public const string Name = "Peppol Oman Tax Data Document";

    private const string ResourcePrefix = "Xena.Ubl21.Tdd.Om.Rules/";

    /// <summary>The rules 1.0.0 (1 Schematron file). Deprecated: a newer version replaces it; kept to validate older documents.</summary>
    public static TddRuleSet V100 { get; } = new(
        "om-1.0.0", Name, "1.0.0", OmTdd10DocumentTypes.TaxData, OmTddSchemas.Instance, typeof(OmTddRules).Assembly, ResourcePrefix,
        ["1.0.0/peppol-om-tdd.sch"], null, true);

    /// <summary>The rules 1.0.1 (1 Schematron file).</summary>
    public static TddRuleSet V101 { get; } = new(
        "om-1.0.1", Name, "1.0.1", OmTdd10DocumentTypes.TaxData, OmTddSchemas.Instance, typeof(OmTddRules).Assembly, ResourcePrefix,
        ["1.0.1/peppol-om-tdd.sch"], null, false);

    /// <summary>The rules 1.0.2 (1 Schematron file). Mandatory from 1 February 2027; until then the previous version is in force.</summary>
    public static TddRuleSet V102 { get; } = new(
        "om-1.0.2", Name, "1.0.2", OmTdd10DocumentTypes.TaxData, OmTddSchemas.Instance, typeof(OmTddRules).Assembly, ResourcePrefix,
        ["1.0.2/peppol-om-tdd.sch"], new DateOnly(2027, 2, 1), false);

    /// <summary>Every rule set, the oldest version first.</summary>
    public static IReadOnlyList<TddRuleSet> All { get; } = [V100, V101, V102];

    /// <summary>The rule set of an id (as <c>om-1.0.2</c>); <c>null</c> if there is none.</summary>
    public static TddRuleSet? Get(string id) => All.FirstOrDefault(r => r.Id == id);

    /// <summary>The rule set in force on a day (today if not given), see <see cref="TddRuleSet.InForce"/>.</summary>
    public static TddRuleSet InForce(DateOnly? on = null) =>
        TddRuleSet.InForce(All, on ?? DateOnly.FromDateTime(DateTime.Today))!;
}
