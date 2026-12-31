namespace Xena.Ubl21.Tdd.Uae;

/// <summary>The codes of the code lists of the TDD.</summary>
public static class UaeTddCodes
{
    /// <summary>The code of a <see cref="UaeTddDocumentTypeCode"/> (as <c>S</c>).</summary>
    public static string Code(this UaeTddDocumentTypeCode value) => value switch
    {
            UaeTddDocumentTypeCode.Submit => "S",
            UaeTddDocumentTypeCode.Resubmit => "R",
            UaeTddDocumentTypeCode.Withdraw => "W",
            UaeTddDocumentTypeCode.Failed => "F",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="UaeTddDocumentTypeCode"/> of a code; <c>null</c> for an unknown code.</summary>
    public static UaeTddDocumentTypeCode? DocumentTypeCodeOf(string? code) => code switch
    {
            "S" => UaeTddDocumentTypeCode.Submit,
            "R" => UaeTddDocumentTypeCode.Resubmit,
            "W" => UaeTddDocumentTypeCode.Withdraw,
            "F" => UaeTddDocumentTypeCode.Failed,
        _ => null,
    };

    /// <summary>The code of a <see cref="UaeTddDocumentScope"/> (as <c>D</c>).</summary>
    public static string Code(this UaeTddDocumentScope value) => value switch
    {
            UaeTddDocumentScope.Domestic => "D",
            UaeTddDocumentScope.InternationalPeppol => "IP",
            UaeTddDocumentScope.InternationalNonPeppol => "INP",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="UaeTddDocumentScope"/> of a code; <c>null</c> for an unknown code.</summary>
    public static UaeTddDocumentScope? DocumentScopeOf(string? code) => code switch
    {
            "D" => UaeTddDocumentScope.Domestic,
            "IP" => UaeTddDocumentScope.InternationalPeppol,
            "INP" => UaeTddDocumentScope.InternationalNonPeppol,
        _ => null,
    };

    /// <summary>The code of a <see cref="UaeTddReporterRole"/> (as <c>01</c>).</summary>
    public static string Code(this UaeTddReporterRole value) => value switch
    {
            UaeTddReporterRole.Sender => "01",
            UaeTddReporterRole.Receiver => "02",
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null),
    };

    /// <summary>The <see cref="UaeTddReporterRole"/> of a code; <c>null</c> for an unknown code.</summary>
    public static UaeTddReporterRole? ReporterRoleOf(string? code) => code switch
    {
            "01" => UaeTddReporterRole.Sender,
            "02" => UaeTddReporterRole.Receiver,
        _ => null,
    };
}
