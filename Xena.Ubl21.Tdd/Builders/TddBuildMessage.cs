namespace Xena.Ubl21.Tdd.Builders;

/// <summary>A message of the check of the required fields of a Tax Data Document builder.</summary>
/// <param name="Severity">Whether it is an error or a warning.</param>
/// <param name="Text">The text of the message.</param>
public sealed record TddBuildMessage(TddBuildSeverity Severity, string Text)
{
    /// <inheritdoc/>
    public override string ToString() => $"{Severity}: {Text}";
}
