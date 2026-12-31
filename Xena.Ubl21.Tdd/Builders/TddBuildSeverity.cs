namespace Xena.Ubl21.Tdd.Builders;

/// <summary>The severity of a <see cref="TddBuildMessage"/>.</summary>
public enum TddBuildSeverity
{
    /// <summary>A warning: the document can still be built.</summary>
    Warning,

    /// <summary>An error: a required field is missing or invalid, the document is not built.</summary>
    Error,
}
