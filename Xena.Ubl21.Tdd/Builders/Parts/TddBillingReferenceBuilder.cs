using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds a billing reference of a reported document: the ID (and its scheme) and the issue date of the preceding invoice.</summary>
public sealed class TddBillingReferenceBuilder : TddPartBuilder<BillingReferenceType>
{
    /// <summary>Makes a builder of a profile.</summary>
    public TddBillingReferenceBuilder(TddPartProfile profile)
        : base(profile)
    {
    }

    /// <summary>The ID of the preceding invoice.</summary>
    public string? Id { get; set; }

    /// <summary>The scheme of <see cref="Id"/>; optional.</summary>
    public string? IdScheme { get; set; }

    /// <summary>The issue date of the preceding invoice; optional.</summary>
    public DateOnly? IssueDate { get; set; }

    /// <summary>Takes the fields of a UBL billing reference (its invoice document reference).</summary>
    public TddBillingReferenceBuilder InitFromUbl(BillingReferenceType billingReference)
    {
        ArgumentNullException.ThrowIfNull(billingReference);
        if (billingReference.InvoiceDocumentReference is { } reference)
        {
            if (reference.ID is { } id)
            {
                Id = id.Value;
                IdScheme = id.SchemeID;
            }

            IssueDate = reference.IssueDate?.Value.Date;
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log) => TddBuilderChecks.Required(log, Profile.ErrorPrefix("BillingReference"), "ID", Id);

    /// <inheritdoc/>
    protected override BillingReferenceType Create()
    {
        var reference = new DocumentReferenceType { ID = new IDType(Id!) { SchemeID = IdScheme } };
        if (IssueDate is { } issueDate)
        {
            reference.IssueDate = new IssueDateType(issueDate);
        }

        return new BillingReferenceType { InvoiceDocumentReference = reference };
    }
}
