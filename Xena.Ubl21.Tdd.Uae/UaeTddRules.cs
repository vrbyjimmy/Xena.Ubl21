namespace Xena.Ubl21.Tdd.Uae;

/// <summary>
/// The official validation artefacts of the Peppol UAE Tax Data Document: the XML schema and the Schematron rules of each published version,
/// embedded unchanged. Validate with <see cref="TddRuleSet.Validate(Stream, Xena.Schematron.SchematronValidationOptions?, CancellationToken)"/>
/// of a rule set, or with <see cref="InForce"/> for the rules in force on a day.
/// </summary>
public static class UaeTddRules
{
    /// <summary>The name of the rule sets.</summary>
    public const string Name = "Peppol UAE Tax Data Document";

    private const string ResourcePrefix = "Xena.Ubl21.Tdd.Uae.Rules/";

    /// <summary>The rules 1.0.0 (1 Schematron file). Deprecated: a newer version replaces it; kept to validate older documents.</summary>
    public static TddRuleSet V100 { get; } = new(
        "uae-1.0.0", Name, "1.0.0", UaeTdd10DocumentTypes.TaxData, UaeTddSchemas.Instance, typeof(UaeTddRules).Assembly, ResourcePrefix,
        ["1.0.0/peppol-ae-tdd-1.0.0.sch"], null, true);

    /// <summary>The rules 1.0.1 (1 Schematron file). Deprecated: a newer version replaces it; kept to validate older documents.</summary>
    public static TddRuleSet V101 { get; } = new(
        "uae-1.0.1", Name, "1.0.1", UaeTdd10DocumentTypes.TaxData, UaeTddSchemas.Instance, typeof(UaeTddRules).Assembly, ResourcePrefix,
        ["1.0.1/peppol-ae-tdd-1.0.1.sch"], null, true);

    /// <summary>The rules 1.0.2 (1 Schematron file). Deprecated: a newer version replaces it; kept to validate older documents.</summary>
    public static TddRuleSet V102 { get; } = new(
        "uae-1.0.2", Name, "1.0.2", UaeTdd10DocumentTypes.TaxData, UaeTddSchemas.Instance, typeof(UaeTddRules).Assembly, ResourcePrefix,
        ["1.0.2/peppol-ae-tdd-1.0.2.sch"], null, true);

    /// <summary>The rules 1.0.3 (1 Schematron file). Deprecated: a newer version replaces it; kept to validate older documents.</summary>
    public static TddRuleSet V103 { get; } = new(
        "uae-1.0.3", Name, "1.0.3", UaeTdd10DocumentTypes.TaxData, UaeTddSchemas.Instance, typeof(UaeTddRules).Assembly, ResourcePrefix,
        ["1.0.3/peppol-ae-tdd-1.0.3.sch"], null, true);

    /// <summary>The rules 1.0.4 (1 Schematron file).</summary>
    public static TddRuleSet V104 { get; } = new(
        "uae-1.0.4", Name, "1.0.4", UaeTdd10DocumentTypes.TaxData, UaeTddSchemas.Instance, typeof(UaeTddRules).Assembly, ResourcePrefix,
        ["1.0.4/peppol-ae-tdd-1.0.4.sch"], null, false);

    /// <summary>The rules 1.0.5 (1 Schematron file).</summary>
    public static TddRuleSet V105 { get; } = new(
        "uae-1.0.5", Name, "1.0.5", UaeTdd10DocumentTypes.TaxData, UaeTddSchemas.Instance, typeof(UaeTddRules).Assembly, ResourcePrefix,
        ["1.0.5/peppol-ae-tdd-1.0.5.sch"], null, false);

    /// <summary>Every rule set, the oldest version first.</summary>
    public static IReadOnlyList<TddRuleSet> All { get; } = [V100, V101, V102, V103, V104, V105];

    /// <summary>The rule set of an id (as <c>uae-1.0.5</c>); <c>null</c> if there is none.</summary>
    public static TddRuleSet? Get(string id) => All.FirstOrDefault(r => r.Id == id);

    /// <summary>The rule set in force on a day (today if not given), see <see cref="TddRuleSet.InForce"/>.</summary>
    public static TddRuleSet InForce(DateOnly? on = null) =>
        TddRuleSet.InForce(All, on ?? DateOnly.FromDateTime(DateTime.Today))!;
}
