namespace Xena.Ubl21.Tdd.Uae;

/// <summary>The type code of a TDD (tns:DocumentTypeCode). <see cref="UaeTddCodes"/> converts it to and from its code.</summary>
public enum UaeTddDocumentTypeCode
{
    /// <summary>Submitting a Tax Data Document. Code <c>S</c>.</summary>
    Submit,

    /// <summary>A TDD sent to revise a previously reported TDD. Code <c>R</c>.</summary>
    Resubmit,

    /// <summary>A previously reported TDD is withdrawn. Code <c>W</c>.</summary>
    Withdraw,

    /// <summary>The document failed validation. Code <c>F</c>.</summary>
    Failed,
}
