using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Om.V10;

namespace Xena.Ubl21.Tdd.Om.Builders;

/// <summary>
/// Builds a Peppol Oman Tax Data Document 1.0 (<see cref="TaxDataType"/>): the header set here, the reported transaction made by
/// <see cref="WithReportedTransaction(Action{OmTdd10ReportedTransactionBuilder})"/> (from a UBL invoice or credit note, or by hand).
/// </summary>
/// <example>
/// <code>
/// var tdd = new OmTdd10Builder
/// {
///     Uuid = Guid.NewGuid().ToString(),
///     DocumentTypeCode = OmTddDocumentTypeCode.Submit,
///     DocumentScope = OmTddDocumentScope.Domestic,
///     ReporterRole = OmTddReporterRole.Sender,
///     ReportingParty = PeppolParticipantId.WithDefaultScheme("0235:1234567890"),
///     ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:000000"),
///     ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
/// }.WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow();
/// </code>
/// </example>
public sealed class OmTdd10Builder : TddBuilder<TaxDataType>
{
    /// <summary>The customization ID of the TDD: <c>urn:peppol:taxdata:om-1</c> (Oman Solution Architecture 1.0.5, 11.2.2).</summary>
    public const string DefaultCustomizationId = "urn:peppol:taxdata:om-1";

    /// <summary>The profile ID (the process) of the TDD: <c>urn:peppol:taxreporting</c>.</summary>
    public const string DefaultProfileId = "urn:peppol:taxreporting";

    private const string ErrorPrefix = "Error in Peppol OM TDD 1.0 builder: ";

    /// <summary>Makes a builder of the default customization and profile ID, a random UUID, issued now.</summary>
    public OmTdd10Builder()
    {
        SetRandomUuid();
        SetIssueDateTime(DateTimeOffset.Now);
    }

    /// <summary>The customization ID (<see cref="DefaultCustomizationId"/> by default).</summary>
    public string? CustomizationId { get; set; } = DefaultCustomizationId;

    /// <summary>The profile ID (<see cref="DefaultProfileId"/> by default).</summary>
    public string? ProfileId { get; set; } = DefaultProfileId;

    /// <summary>
    /// The UUID of the TDD (TDT-003): a UUID of version 4 made by C2 or C3 (Oman Solution Architecture 1.0.5, 11.2.3), see
    /// <see cref="SetRandomUuid"/>.
    /// </summary>
    public string? Uuid { get; set; }

    /// <summary>The issue date of the TDD (today by default).</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>The issue time of the TDD, with its offset (now by default). Written with milliseconds at most, UTC if it has no offset.</summary>
    public XmlOffsetTime? IssueTime { get; set; }

    /// <summary>The type of the TDD (submit, resubmit, withdraw, failed).</summary>
    public OmTddDocumentTypeCode? DocumentTypeCode { get; set; }

    /// <summary>The scope of the reported document.</summary>
    public OmTddDocumentScope? DocumentScope { get; set; }

    /// <summary>The role of the reporter (sender or receiver of the reported document).</summary>
    public OmTddReporterRole? ReporterRole { get; set; }

    /// <summary>The Peppol participant identifier of C1 / C4 of the business document.</summary>
    public PeppolParticipantId? ReportingParty { get; set; }

    /// <summary>The Peppol participant identifier of C5, the receiver of the TDD; must be of the ICD 0242.</summary>
    public PeppolParticipantId? ReceivingParty { get; set; }

    /// <summary>The Peppol participant identifier of C2 / C3 of the business document (the service provider); must be of the ICD 0242.</summary>
    public PeppolParticipantId? ReportersRepresentative { get; set; }

    /// <summary>The reported transaction (exactly one in Oman).</summary>
    public ReportedTransactionType? ReportedTransaction { get; set; }

    /// <summary>Sets <see cref="Uuid"/> to a new random UUID (version 4).</summary>
    public OmTdd10Builder SetRandomUuid()
    {
        Uuid = Guid.NewGuid().ToString();
        return this;
    }

    /// <summary>Sets the issue date and time of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public OmTdd10Builder SetIssueDateTime(DateTimeOffset? dateTime)
    {
        IssueDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        IssueTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>
    /// Builds the reported transaction by a <see cref="OmTdd10ReportedTransactionBuilder"/> of this builder's log and sets
    /// <see cref="ReportedTransaction"/> (to <c>null</c> when a required field of it is missing).
    /// </summary>
    public OmTdd10Builder WithReportedTransaction(Action<OmTdd10ReportedTransactionBuilder> configure)
    {
        ReportedTransaction = BuildPart<OmTdd10ReportedTransactionBuilder, ReportedTransactionType>(new(), configure, nameof(ReportedTransaction));
        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var ok = TddBuilderChecks.Required(log, ErrorPrefix, "CustomizationID", CustomizationId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ProfileID", ProfileId);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "UUID", Uuid);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueDate", IssueDate);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "IssueTime", IssueTime);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentTypeCode", DocumentTypeCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentScope", DocumentScope);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReporterRole", ReporterRole);
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReportingParty", ReportingParty);
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReceivingParty", ReceivingParty, "0242");
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReportersRepresentative", ReportersRepresentative, "0242");
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReportedTransaction", ReportedTransaction);
        return ok;
    }

    /// <inheritdoc/>
    protected override TaxDataType Create() => new()
    {
        CustomizationID = new CustomizationIDType(CustomizationId!),
        ProfileID = new ProfileIDType(ProfileId!),
        UUID = new UUIDType(Uuid!),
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
