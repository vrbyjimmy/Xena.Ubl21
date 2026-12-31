namespace Xena.Ubl21.Tdd.Sk;

/// <summary>The type code of a TDD (pxs:TaxDataTypeCode). <see cref="SkTddCodes"/> converts it to and from its code.</summary>
public enum SkTddTaxDataTypeCode
{
    /// <summary>Submitting a Tax Data Document. Code <c>S</c>.</summary>
    Submit,

    /// <summary>A TDD sent to revise a previously reported TDD. Code <c>R</c>.</summary>
    Resubmit,

    /// <summary>A previously reported TDD is disregarded. Code <c>D</c>.</summary>
    Disregard,
}
