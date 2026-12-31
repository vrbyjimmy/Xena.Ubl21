using Xena.Ubl21.CommonBasicComponents;
using Xena.Ubl21.Tdd.Builders;
using Xena.Ubl21.Tdd.Builders.Parts;
using Xena.Ubl21.Tdd.Sk.V10;

namespace Xena.Ubl21.Tdd.Sk.Builders;

/// <summary>
/// Builds a Peppol Slovak Tax Data Document 1.1.0 (<see cref="TaxDataType"/>): the header set here, the reported transaction made by
/// <see cref="WithReportedTransaction(Action{SkTdd110ReportedTransactionBuilder})"/> (from a UBL invoice or credit note, or by hand).
/// </summary>
/// <example>
/// <code>
/// var tdd = new SkTdd110Builder
/// {
///     TaxDataTypeCode = SkTddTaxDataTypeCode.Submit,
///     DocumentScope = SkTddDocumentScope.Domestic,
///     ReporterRole = SkTddReporterRole.Sender,
///     TaxAuthorityId = "SK",
///     ReportingParty = PeppolParticipantId.WithDefaultScheme("0245:1234567890"),
///     ReceivingParty = PeppolParticipantId.WithDefaultScheme("0242:000000"),
///     ReportersRepresentative = PeppolParticipantId.WithDefaultScheme("0242:987654"),
/// }.WithReportedTransaction(t => t.InitFromInvoice(invoice)).BuildOrThrow();
/// </code>
/// </example>
public sealed class SkTdd110Builder : TddBuilder<TaxDataType>
{
    /// <summary>The customization ID of the TDD: <c>urn:peppol:taxdata:sk-1</c>.</summary>
    public const string DefaultCustomizationId = "urn:peppol:taxdata:sk-1";

    /// <summary>The profile ID (the process) of the TDD: <c>urn:peppol:taxreporting</c>.</summary>
    public const string DefaultProfileId = "urn:peppol:taxreporting";

    private const string ErrorPrefix = "Error in Peppol SK TDD 1.1.0 builder: ";

    private object? _transactionBuiltFor;

    /// <summary>The profile of the builders of the parts of the reported document of the Slovak TDD 1.1.0.</summary>
    public static TddPartProfile PartProfile { get; } = new("Peppol SK TDD 1.1.0", TaxCategoryIdRequired: true, ItemTaxCategoryRequired: true,
        TaxExemptionOfItemsAndAllowances: false, PaymentMandate: true);

    /// <summary>Makes a builder of the default customization and profile ID, a random UUID, issued now.</summary>
    public SkTdd110Builder()
    {
        SetRandomUuid();
        SetIssueDateTime(DateTimeOffset.Now);
    }

    /// <summary>The customization ID (<see cref="DefaultCustomizationId"/> by default).</summary>
    public string? CustomizationId { get; set; } = DefaultCustomizationId;

    /// <summary>The profile ID (<see cref="DefaultProfileId"/> by default).</summary>
    public string? ProfileId { get; set; } = DefaultProfileId;

    /// <summary>The UUID of the TDD (a random UUID by default).</summary>
    public string? Uuid { get; set; }

    /// <summary>The issue date of the TDD (today by default).</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>The issue time of the TDD, with its offset (now by default). Written with milliseconds at most, UTC if it has no offset.</summary>
    public XmlOffsetTime? IssueTime { get; set; }

    /// <summary>The type of the TDD (submit, resubmit, disregard).</summary>
    public SkTddTaxDataTypeCode? TaxDataTypeCode { get; set; }

    /// <summary>The scope of the reported document.</summary>
    public SkTddDocumentScope? DocumentScope { get; set; }

    /// <summary>The role of the reporter (sender or receiver of the reported document).</summary>
    public SkTddReporterRole? ReporterRole { get; set; }

    /// <summary>The ID of the tax authority.</summary>
    public string? TaxAuthorityId { get; set; }

    /// <summary>The name of the tax authority; optional.</summary>
    public string? TaxAuthorityName { get; set; }

    /// <summary>The Peppol participant identifier of C1 / C4 of the business document.</summary>
    public PeppolParticipantId? ReportingParty { get; set; }

    /// <summary>The Peppol participant identifier of C5, the receiver of the TDD; must be of the ICD 0242.</summary>
    public PeppolParticipantId? ReceivingParty { get; set; }

    /// <summary>The Peppol participant identifier of C2 / C3 of the business document (the service provider); must be of the ICD 0242.</summary>
    public PeppolParticipantId? ReportersRepresentative { get; set; }

    /// <summary>The reported transaction.</summary>
    public ReportedTransactionType? ReportedTransaction { get; set; }

    /// <summary>Sets <see cref="Uuid"/> to a new random UUID (version 4).</summary>
    public SkTdd110Builder SetRandomUuid()
    {
        Uuid = Guid.NewGuid().ToString();
        return this;
    }

    /// <summary>Sets the issue date and time of a date and time (both <c>null</c> for <c>null</c>).</summary>
    public SkTdd110Builder SetIssueDateTime(DateTimeOffset? dateTime)
    {
        IssueDate = dateTime is { } d ? DateOnly.FromDateTime(d.DateTime) : null;
        IssueTime = dateTime is { } t ? TddBuilderChecks.TimeOf(t) : null;
        return this;
    }

    /// <summary>
    /// Builds the reported transaction by a <see cref="SkTdd110ReportedTransactionBuilder"/> of this builder's log and sets
    /// <see cref="ReportedTransaction"/> (to <c>null</c> when a required field of it is missing). Needs <see cref="TaxDataTypeCode"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException"><see cref="TaxDataTypeCode"/> is not set.</exception>
    public SkTdd110Builder WithReportedTransaction(Action<SkTdd110ReportedTransactionBuilder> configure)
    {
        if (TaxDataTypeCode is not { } code)
        {
            throw new InvalidOperationException("The ReportedTransaction can only be built after the TaxDataTypeCode is set.");
        }

        _transactionBuiltFor = code;
        ReportedTransaction = BuildPart<SkTdd110ReportedTransactionBuilder, ReportedTransactionType>(new(code), configure, nameof(ReportedTransaction));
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
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "TaxDataTypeCode", TaxDataTypeCode);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "DocumentScope", DocumentScope);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReporterRole", ReporterRole);
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "TaxAuthorityID", TaxAuthorityId);
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReportingParty", ReportingParty);
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReceivingParty", ReceivingParty, "0242");
        ok &= TddBuilderChecks.CheckParticipant(log, ErrorPrefix, "ReportersRepresentative", ReportersRepresentative, "0242");
        ok &= TddBuilderChecks.Required(log, ErrorPrefix, "ReportedTransaction", ReportedTransaction);
        if (ReportedTransaction is not null && _transactionBuiltFor is not null && !Equals(_transactionBuiltFor, TaxDataTypeCode))
        {
            log.Error(ErrorPrefix + "The ReportedTransaction was built for another TaxDataTypeCode: build it again after changing them");
            ok = false;
        }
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
        TaxDataTypeCode = new ReferencedDocumentTypeCodeType(TaxDataTypeCode!.Value.Code()),
        DocumentScope = new TaxDataDocumentScopeType(DocumentScope!.Value.Code()),
        ReporterRole = new TaxDataDocumentReporterRoleType(ReporterRole!.Value.Code()),
        TaxAuthority = new TaxAuthorityType
        {
            ID = new IDType(TaxAuthorityId!),
            Name = string.IsNullOrEmpty(TaxAuthorityName) ? null : new NameType(TaxAuthorityName),
        },
        ReportingParty = TddParties.Endpoint(ReportingParty!),
        ReceivingParty = TddParties.Endpoint(ReceivingParty!),
        ReportersRepresentative = TddParties.Identification(ReportersRepresentative!),
        ReportedTransaction = [ReportedTransaction!],
    };
}
