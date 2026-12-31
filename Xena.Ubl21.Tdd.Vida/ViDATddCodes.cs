namespace Xena.Ubl21.Tdd.Vida;

/// <summary>The codes of the code lists of the TDD.</summary>
public static class ViDATddCodes
{
    /// <summary>The code of a <see cref="ViDATddTaxDataTypeCode"/> (as <c>S</c>).</summary>
    public static string Code(this ViDATddTaxDataTypeCode value) => value switch
    {
            ViDATddTaxDataTypeCode.Submit => "S",
            ViDATddTaxDataTypeCode.Resubmit => "R",
            ViDATddTaxDataTypeCode.Disregard => "D",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="ViDATddTaxDataTypeCode"/> of a code; <c>null</c> for an unknown code.</summary>
    public static ViDATddTaxDataTypeCode? TaxDataTypeCodeOf(string? code) => code switch
    {
            "S" => ViDATddTaxDataTypeCode.Submit,
            "R" => ViDATddTaxDataTypeCode.Resubmit,
            "D" => ViDATddTaxDataTypeCode.Disregard,
        _ => null,
    };

    /// <summary>The code of a <see cref="ViDATddDocumentScope"/> (as <c>D</c>).</summary>
    public static string Code(this ViDATddDocumentScope value) => value switch
    {
            ViDATddDocumentScope.Domestic => "D",
            ViDATddDocumentScope.IntraCommunity => "IC",
            ViDATddDocumentScope.International => "INTL",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="ViDATddDocumentScope"/> of a code; <c>null</c> for an unknown code.</summary>
    public static ViDATddDocumentScope? DocumentScopeOf(string? code) => code switch
    {
            "D" => ViDATddDocumentScope.Domestic,
            "IC" => ViDATddDocumentScope.IntraCommunity,
            "INTL" => ViDATddDocumentScope.International,
        _ => null,
    };

    /// <summary>The code of a <see cref="ViDATddReporterRole"/> (as <c>C2</c>).</summary>
    public static string Code(this ViDATddReporterRole value) => value switch
    {
            ViDATddReporterRole.Sender => "C2",
            ViDATddReporterRole.Receiver => "C3",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="ViDATddReporterRole"/> of a code; <c>null</c> for an unknown code.</summary>
    public static ViDATddReporterRole? ReporterRoleOf(string? code) => code switch
    {
            "C2" => ViDATddReporterRole.Sender,
            "C3" => ViDATddReporterRole.Receiver,
        _ => null,
    };
}
