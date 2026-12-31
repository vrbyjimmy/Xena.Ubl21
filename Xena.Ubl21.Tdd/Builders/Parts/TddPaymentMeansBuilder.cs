using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds a payment means: its code, payment ID, card, payee account and (where the TDD has it) the payment mandate.</summary>
public sealed class TddPaymentMeansBuilder : TddPartBuilder<PaymentMeansType>
{
    /// <summary>Makes a builder of a profile.</summary>
    public TddPaymentMeansBuilder(TddPartProfile profile)
        : base(profile)
    {
    }

    /// <summary>The payment means code (as <c>30</c>).</summary>
    public string? PaymentMeansCode { get; set; }

    /// <summary>The name of the code; optional.</summary>
    public string? PaymentMeansCodeName { get; set; }

    /// <summary>The remittance information; optional.</summary>
    public string? PaymentId { get; set; }

    /// <summary>The primary account number of a card; optional.</summary>
    public string? CardPrimaryAccountNumberId { get; set; }

    /// <summary>The network of the card.</summary>
    public string? CardNetworkId { get; set; }

    /// <summary>The holder of the card; optional.</summary>
    public string? CardHolderName { get; set; }

    /// <summary>The account of the payee (as an IBAN); optional.</summary>
    public string? PayeeFinancialAccountId { get; set; }

    /// <summary>The scheme of <see cref="PayeeFinancialAccountId"/>; optional.</summary>
    public string? PayeeFinancialAccountIdScheme { get; set; }

    /// <summary>The branch of the payee's account (as a BIC); optional.</summary>
    public string? PayeeFinancialInstitutionBranchId { get; set; }

    /// <summary>The scheme of <see cref="PayeeFinancialInstitutionBranchId"/>; optional.</summary>
    public string? PayeeFinancialInstitutionBranchIdScheme { get; set; }

    /// <summary>The mandate reference of a direct debit; optional (only where <see cref="TddPartProfile.PaymentMandate"/>).</summary>
    public string? PaymentMandateId { get; set; }

    /// <summary>The debited account of a direct debit; optional (only where <see cref="TddPartProfile.PaymentMandate"/>).</summary>
    public string? PayerFinancialAccountId { get; set; }

    /// <summary>Takes the fields of a UBL payment means.</summary>
    public TddPaymentMeansBuilder InitFromUbl(PaymentMeansType paymentMeans)
    {
        ArgumentNullException.ThrowIfNull(paymentMeans);
        if (paymentMeans.PaymentMeansCode is { } code)
        {
            PaymentMeansCode = code.Value;
            PaymentMeansCodeName = code.Name;
        }

        if (paymentMeans.PaymentID.Count > 0)
        {
            PaymentId = paymentMeans.PaymentID[0].Value;
        }

        if (paymentMeans.CardAccount is { } card)
        {
            CardPrimaryAccountNumberId = card.PrimaryAccountNumberID?.Value;
            CardNetworkId = card.NetworkID?.Value;
            CardHolderName = card.HolderName?.Value;
        }

        if (paymentMeans.PayeeFinancialAccount is { } account)
        {
            if (account.ID is { } id)
            {
                PayeeFinancialAccountId = id.Value;
                PayeeFinancialAccountIdScheme = id.SchemeID;
            }

            if (account.FinancialInstitutionBranch?.ID is { } branch)
            {
                PayeeFinancialInstitutionBranchId = branch.Value;
                PayeeFinancialInstitutionBranchIdScheme = branch.SchemeID;
            }
        }

        if (Profile.PaymentMandate && paymentMeans.PaymentMandate is { } mandate)
        {
            PaymentMandateId = mandate.ID?.Value;
            PayerFinancialAccountId = mandate.PayerFinancialAccount?.ID?.Value;
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log) =>
        TddBuilderChecks.Required(log, Profile.ErrorPrefix("PaymentMeans"), "PaymentMeansCode", PaymentMeansCode);

    /// <inheritdoc/>
    protected override PaymentMeansType Create()
    {
        var result = new PaymentMeansType { PaymentMeansCode = new PaymentMeansCodeType(PaymentMeansCode!) { Name = PaymentMeansCodeName } };
        if (!string.IsNullOrEmpty(PaymentId))
        {
            result.PaymentID.Add(new PaymentIDType(PaymentId));
        }

        if (!string.IsNullOrEmpty(CardPrimaryAccountNumberId))
        {
            result.CardAccount = new CardAccountType
            {
                PrimaryAccountNumberID = new PrimaryAccountNumberIDType(CardPrimaryAccountNumberId),
                NetworkID = new NetworkIDType(CardNetworkId ?? string.Empty),
                HolderName = string.IsNullOrEmpty(CardHolderName) ? null : new HolderNameType(CardHolderName),
            };
        }

        if (!string.IsNullOrEmpty(PayeeFinancialAccountId))
        {
            var account = new FinancialAccountType { ID = new IDType(PayeeFinancialAccountId) { SchemeID = PayeeFinancialAccountIdScheme } };
            if (!string.IsNullOrEmpty(PayeeFinancialInstitutionBranchId))
            {
                account.FinancialInstitutionBranch = new BranchType
                {
                    ID = new IDType(PayeeFinancialInstitutionBranchId) { SchemeID = PayeeFinancialInstitutionBranchIdScheme },
                };
            }

            result.PayeeFinancialAccount = account;
        }

        if (Profile.PaymentMandate && (!string.IsNullOrEmpty(PaymentMandateId) || !string.IsNullOrEmpty(PayerFinancialAccountId)))
        {
            var mandate = new PaymentMandateType();
            if (!string.IsNullOrEmpty(PaymentMandateId))
            {
                mandate.ID = new IDType(PaymentMandateId);
            }

            if (!string.IsNullOrEmpty(PayerFinancialAccountId))
            {
                mandate.PayerFinancialAccount = new FinancialAccountType { ID = new IDType(PayerFinancialAccountId) };
            }

            result.PaymentMandate = mandate;
        }

        return result;
    }
}
