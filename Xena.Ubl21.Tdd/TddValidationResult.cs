using System.Xml.Schema;
using Xena.Schematron;

namespace Xena.Ubl21.Tdd;

/// <summary>The result of the validation of a Tax Data Document by a <see cref="TddRuleSet"/>.</summary>
public sealed class TddValidationResult
{
    internal TddValidationResult(TddRuleSet ruleSet, IReadOnlyList<UblValidationError> schemaErrors, IReadOnlyList<SchematronResult> schematronResults)
    {
        RuleSet = ruleSet;
        SchemaErrors = schemaErrors;
        SchematronResults = schematronResults;
    }

    /// <summary>The rule set the document was validated by.</summary>
    public TddRuleSet RuleSet { get; }

    /// <summary>The errors and warnings of the XML schema (empty when the document is valid by it).</summary>
    public IReadOnlyList<UblValidationError> SchemaErrors { get; }

    /// <summary>
    /// The result of each Schematron file of the rule set, in its order; empty when the XML schema found an error (the Schematron
    /// rules are not run on a document the schema refuses).
    /// </summary>
    public IReadOnlyList<SchematronResult> SchematronResults { get; }

    /// <summary>Every failed assert and successful report of the Schematron files, in their order.</summary>
    public IEnumerable<SchematronFailure> Failures => SchematronResults.SelectMany(r => r.Failures);

    /// <summary>The failures of <see cref="Failures"/> of the severity error or fatal.</summary>
    public IEnumerable<SchematronFailure> Errors => SchematronResults.SelectMany(r => r.Errors);

    /// <summary>The failures of <see cref="Failures"/> of the severity warning.</summary>
    public IEnumerable<SchematronFailure> Warnings => SchematronResults.SelectMany(r => r.Warnings);

    /// <summary>Whether the document is valid: no error of the XML schema and no error of any Schematron file.</summary>
    public bool IsValid => !SchemaErrors.Any(e => e.Severity == XmlSeverityType.Error) && SchematronResults.All(r => r.IsValid);

    /// <inheritdoc/>
    public override string ToString() =>
        $"{RuleSet.Id}: {(IsValid ? "valid" : "not valid")} ({SchemaErrors.Count(e => e.Severity == XmlSeverityType.Error)} schema errors, {Errors.Count()} rule errors, {Warnings.Count()} warnings)";
}
