using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Uae.V10;

namespace Xena.Ubl21.Tdd.Uae.Builders;

/// <summary>
/// Builds a Peppol UAE Tax Data Document 1.0 (<see cref="TaxDataType"/>): the header set here, the reported transaction made by
/// <see cref="WithReportedTransaction(Action{UaeTdd10ReportedTransactionBuilder})"/> (from a UBL invoice or credit note, or by hand).
/// </summary>
/// <example>
/// <code>
/// var tdd = new UaeTdd10Builder
/// {
///     DocumentTypeCode = UaeTddDocumentTypeCode.Submit,
///     DocumentScope = UaeTddDocumentScope.Domestic,
///     ReporterRole = UaeTddReporterRole.Sender,
///     ReportingParty = PeppolParticipantId.WithDefaultScheme("0235:1234567890"),
///     ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:000000"),
///     ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
/// }.WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow();
/// </code>
/// </example>
public sealed class UaeTdd10Builder : TddBuilder<TaxDataType>
{
    /// <summary>The customization ID of the TDD: <c>urn:peppol:taxdata:ae-1</c>.</summary>
    public const string DefaultCustomizationId = "urn:peppol:taxdata:ae-1";

    /// <summary>The profile ID (the process) of the TDD: <c>urn:peppol:taxreporting</c>.</summary>
    public const string DefaultProfileId = "urn:peppol:taxreporting";

    private const string ErrorPrefix = "Error in Peppol UAE TDD 1.0 builder: ";

    private object? _transactionBuiltFor;

    /// <summary>Makes a builder of the default customization and profile ID, issued now.</summary>
    public UaeTdd10Builder()
    {
        SetIssueDateTime(DateTimeOffset.Now);
    }

    /// <summary>The customization ID (<see cref="DefaultCustomizationId"/> by default).</summary>
    public string? CustomizationId { get; set; } = DefaultCustomizationId;

    /// <summary>The profile ID (<see cref="DefaultProfileId"/> by default).</summary>
    public string? ProfileId { get; set; } = DefaultProfileId;

    /// <summary>The issue date of the TDD (today by default).</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>The issue time of the TDD, with its offset (now by default). Written with milliseconds at most, UTC if it has no offset.</summary>
    public XmlOffsetTime? IssueTime { get; set; }

    /// <summary>The type of the TDD (submit, resubmit, withdraw, failed).</summary>
    public UaeTddDocumentTypeCode? DocumentTypeCode { get; set; }

    /// <summary>The scope of the reported document.</summary>
    public UaeTddDocumentScope? DocumentScope { get; set; }

    /// <summary>The role of the reporter (sender or receiver of the reported document).</summary>
    public UaeTddReporterRole? ReporterRole { get; set; }

    /// <summary>The Peppol participant identifier of C1 / C4 of the business document.</summary>
    public PeppolParticipantId? ReportingParty { get; set; }

    /// <summary>The Peppol participant identifier of C5, the receiver of the TDD; must be of the ICD 0242.</summary>
    public PeppolParticipantId? ReceivingParty { get; set; }

    /// <summary>The Peppol participant identifier of C2 / C3 of the business document (the service provider); must be of the ICD 0242.</summary>
    public PeppolParticipantId? ReportersRepresentative { get; set; }

    /// <summary>The reported transaction (exactly one in the UAE).</summary>
    public ReportedTransactionType? ReportedTransaction { get; set; }

    /// <summary>Sets the issue date and time of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public UaeTdd10Builder SetIssueDateTime(DateTimeOffset? dateTime)
    {
        IssueDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        IssueTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>
    /// Builds the reported transaction by a <see cref="UaeTdd10ReportedTransactionBuilder"/> of this builder's log and sets
    /// <see cref="ReportedTransaction"/> (to <c>null</c> when a required field of it is missing). Needs <see cref="DocumentTypeCode"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException"><see cref="DocumentTypeCode"/> is not set.</exception>
    public UaeTdd10Builder WithReportedTransaction(Action<UaeTdd10ReportedTransactionBuilder> configure)
    {
        if (DocumentTypeCode is not { } code)
        {
            throw new InvalidOperationException("The ReportedTransaction can only be built after the DocumentTypeCode is set.");
        }

        _transactionBuiltFor = code;
        ReportedTransaction = BuildPart<UaeTdd10ReportedTransactionBuilder, ReportedTransactionType>(new(code), configure, nameof(ReportedTransaction));
        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var ok = TddBuilderChecks.Required(log, ErrorPrefix, "CustomizationID", CustomizationId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ProfileID", ProfileId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueDate", IssueDate);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueTime", IssueTime);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentTypeCode", DocumentTypeCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentScope", DocumentScope);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReporterRole", ReporterRole);
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReportingParty", ReportingParty);
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReceivingParty", ReceivingParty, "0242");
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReportersRepresentative", ReportersRepresentative, "0242");
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReportedTransaction", ReportedTransaction);
        if (ReportedTransaction is not null && _transactionBuiltFor is not null && !Equals(_transactionBuiltFor, DocumentTypeCode))
        {
            log.Error(ErrorPrefix + "The ReportedTransaction was built for another DocumentTypeCode: build it again after changing them");
            ok = false;
        }
        return ok;
    }

    /// <inheritdoc/>
    protected override TaxDataType Create() => new()
    {
        CustomizationID = new CustomizationIDType(CustomizationId!),
        ProfileID = new ProfileIDType(ProfileId!),
        IssueDate = new IssueDateType(IssueDate!.Value),
        IssueTime = new IssueTimeType(TddBuilderChecks.WithMillisAndOffset(IssueTime)!.Value),
        DocumentTypeCode = new TaxDataDocumentTypeCodeType(DocumentTypeCode!.Value.Code()),
        DocumentScope = new TaxDataDocumentScopeType(DocumentScope!.Value.Code()),
        ReporterRole = new TaxDataDocumentReporterRoleType(ReporterRole!.Value.Code()),
        ReportingParty = TddParties.Endpoint(ReportingParty!),
        ReceivingParty = TddParties.Endpoint(ReceivingParty!),
        ReportersRepresentative = TddParties.Identification(ReportersRepresentative!),
        ReportedTransaction = [ReportedTransaction!],
    };
}
