namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>
/// What the builders of the parts of a reported document (tax totals, allowances and charges, items, payment means…) do for one kind and
/// version of Tax Data Document: the name in their messages and the small differences between the Slovak and the ViDA TDD.
/// </summary>
/// <param name="Name">The name of the TDD in the messages (as <c>Peppol SK TDD 1.1.0</c>).</param>
/// <param name="TaxCategoryIdRequired">Whether a tax category needs its ID.</param>
/// <param name="ItemTaxCategoryRequired">Whether an item needs its classified tax category.</param>
/// <param name="TaxExemptionOfItemsAndAllowances">
/// Whether the tax categories of items and allowances / charges keep the tax exemption reason and its code taken from a UBL document.
/// </param>
/// <param name="PaymentMandate">Whether the payment means carry the payment mandate (direct debit).</param>
public sealed record TddPartProfile(
    string Name,
    bool TaxCategoryIdRequired,
    bool ItemTaxCategoryRequired,
    bool TaxExemptionOfItemsAndAllowances,
    bool PaymentMandate)
{
    /// <summary>The prefix of the errors of a builder of a part (as <c>Error in Peppol SK TDD 1.1.0 TaxTotal builder: </c>).</summary>
    public string ErrorPrefix(string part) => $"Error in {Name} {part} builder: ";
}
