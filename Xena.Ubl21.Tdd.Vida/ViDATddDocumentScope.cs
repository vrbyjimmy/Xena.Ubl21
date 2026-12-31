namespace Xena.Ubl21.Tdd.Vida;

/// <summary>The scope of the reported document (pxs:DocumentScope). <see cref="ViDATddCodes"/> converts it to and from its code.</summary>
public enum ViDATddDocumentScope
{
    /// <summary>Reporting on a domestic invoice. Code <c>D</c>.</summary>
    Domestic,

    /// <summary>Reporting on an intra-community (IC) invoice. Code <c>IC</c>.</summary>
    IntraCommunity,

    /// <summary>Reporting on an international invoice exchanged through the Peppol or another network. Code <c>INTL</c>.</summary>
    International,
}
