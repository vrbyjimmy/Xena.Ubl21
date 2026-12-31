namespace Xena.Ubl21.Tdd.Om;

/// <summary>The codes of the code lists of the TDD.</summary>
public static class OmTddCodes
{
    /// <summary>The code of a <see cref="OmTddDocumentTypeCode"/> (as <c>S</c>).</summary>
    public static string Code(this OmTddDocumentTypeCode value) => value switch
    {
            OmTddDocumentTypeCode.Submit => "S",
            OmTddDocumentTypeCode.Resubmit => "R",
            OmTddDocumentTypeCode.Disregard => "D",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="OmTddDocumentTypeCode"/> of a code; <c>null</c> for an unknown code.</summary>
    public static OmTddDocumentTypeCode? DocumentTypeCodeOf(string? code) => code switch
    {
            "S" => OmTddDocumentTypeCode.Submit,
            "R" => OmTddDocumentTypeCode.Resubmit,
            "D" => OmTddDocumentTypeCode.Disregard,
        _ => null,
    };

    /// <summary>The code of a <see cref="OmTddDocumentScope"/> (as <c>D</c>).</summary>
    public static string Code(this OmTddDocumentScope value) => value switch
    {
            OmTddDocumentScope.Domestic => "D",
            OmTddDocumentScope.InternationalPeppol => "IP",
            OmTddDocumentScope.InternationalNonPeppol => "INP",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="OmTddDocumentScope"/> of a code; <c>null</c> for an unknown code.</summary>
    public static OmTddDocumentScope? DocumentScopeOf(string? code) => code switch
    {
            "D" => OmTddDocumentScope.Domestic,
            "IP" => OmTddDocumentScope.InternationalPeppol,
            "INP" => OmTddDocumentScope.InternationalNonPeppol,
        _ => null,
    };

    /// <summary>The code of a <see cref="OmTddReporterRole"/> (as <c>01</c>).</summary>
    public static string Code(this OmTddReporterRole value) => value switch
    {
            OmTddReporterRole.Sender => "01",
            OmTddReporterRole.Receiver => "02",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="OmTddReporterRole"/> of a code; <c>null</c> for an unknown code.</summary>
    public static OmTddReporterRole? ReporterRoleOf(string? code) => code switch
    {
            "01" => OmTddReporterRole.Sender,
            "02" => OmTddReporterRole.Receiver,
        _ => null,
    };
}
