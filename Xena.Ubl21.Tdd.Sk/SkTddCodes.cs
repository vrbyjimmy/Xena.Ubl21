namespace Xena.Ubl21.Tdd.Sk;

/// <summary>The codes of the code lists of the TDD.</summary>
public static class SkTddCodes
{
    /// <summary>The code of a <see cref="SkTddTaxDataTypeCode"/> (as <c>S</c>).</summary>
    public static string Code(this SkTddTaxDataTypeCode value) => value switch
    {
            SkTddTaxDataTypeCode.Submit => "S",
            SkTddTaxDataTypeCode.Resubmit => "R",
            SkTddTaxDataTypeCode.Disregard => "D",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="SkTddTaxDataTypeCode"/> of a code; <c>null</c> for an unknown code.</summary>
    public static SkTddTaxDataTypeCode? TaxDataTypeCodeOf(string? code) => code switch
    {
            "S" => SkTddTaxDataTypeCode.Submit,
            "R" => SkTddTaxDataTypeCode.Resubmit,
            "D" => SkTddTaxDataTypeCode.Disregard,
        _ => null,
    };

    /// <summary>The code of a <see cref="SkTddDocumentScope"/> (as <c>D</c>).</summary>
    public static string Code(this SkTddDocumentScope value) => value switch
    {
            SkTddDocumentScope.Domestic => "D",
            SkTddDocumentScope.IntraCommunity => "IC",
            SkTddDocumentScope.International => "INTL",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="SkTddDocumentScope"/> of a code; <c>null</c> for an unknown code.</summary>
    public static SkTddDocumentScope? DocumentScopeOf(string? code) => code switch
    {
            "D" => SkTddDocumentScope.Domestic,
            "IC" => SkTddDocumentScope.IntraCommunity,
            "INTL" => SkTddDocumentScope.International,
        _ => null,
    };

    /// <summary>The code of a <see cref="SkTddReporterRole"/> (as <c>C2</c>).</summary>
    public static string Code(this SkTddReporterRole value) => value switch
    {
            SkTddReporterRole.Sender => "C2",
            SkTddReporterRole.Receiver => "C3",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="SkTddReporterRole"/> of a code; <c>null</c> for an unknown code.</summary>
    public static SkTddReporterRole? ReporterRoleOf(string? code) => code switch
    {
            "C2" => SkTddReporterRole.Sender,
            "C3" => SkTddReporterRole.Receiver,
        _ => null,
    };
}
