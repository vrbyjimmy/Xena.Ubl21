namespace Xena.Ubl21.Tdd.Om;

/// <summary>The scope of the reported document (tns:DocumentScope). <see cref="OmTddCodes"/> converts it to and from its code.</summary>
public enum OmTddDocumentScope
{
    /// <summary>A domestic document. Code <c>D</c>.</summary>
    Domestic,

    /// <summary>An international document exchanged through the Peppol network. Code <c>IP</c>.</summary>
    InternationalPeppol,

    /// <summary>An international document exchanged outside the Peppol network. Code <c>INP</c>.</summary>
    InternationalNonPeppol,
}
