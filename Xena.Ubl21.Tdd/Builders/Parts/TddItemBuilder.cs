using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds the item of a line: its name, description, commodity classifications and classified tax category.</summary>
public sealed class TddItemBuilder : TddPartBuilder<ItemType>
{
    /// <summary>Makes a builder of a profile.</summary>
    public TddItemBuilder(TddPartProfile profile)
        : base(profile)
    {
    }

    /// <summary>The description; optional.</summary>
    public string? Description { get; set; }

    /// <summary>The name.</summary>
    public string? Name { get; set; }

    /// <summary>The commodity classifications.</summary>
    public List<CommodityClassificationType> CommodityClassifications { get; } = [];

    /// <summary>The classified tax category (required by some TDDs, see <see cref="TddPartProfile.ItemTaxCategoryRequired"/>).</summary>
    public TaxCategoryType? ClassifiedTaxCategory { get; set; }

    /// <summary>Adds a commodity classification built by a <see cref="TddCommodityClassificationBuilder"/> (left out when incomplete, which does not stop the build).</summary>
    public TddItemBuilder AddCommodityClassification(Action<TddCommodityClassificationBuilder> configure)
    {
        if (BuildPart<TddCommodityClassificationBuilder, CommodityClassificationType>(new(Profile), configure, optional: true) is { } classification)
        {
            CommodityClassifications.Add(classification);
        }

        return this;
    }

    /// <summary>Builds the classified tax category by a <see cref="TddTaxCategoryBuilder"/> (<c>null</c> when incomplete).</summary>
    public TddItemBuilder WithClassifiedTaxCategory(Action<TddTaxCategoryBuilder> configure)
    {
        ClassifiedTaxCategory = BuildPart<TddTaxCategoryBuilder, TaxCategoryType>(new(Profile), configure, nameof(ClassifiedTaxCategory));
        return this;
    }

    /// <summary>Takes the fields of a UBL item (its first description and classified tax category).</summary>
    public TddItemBuilder InitFromUbl(ItemType item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (item.Description.Count > 0)
        {
            Description = item.Description[0].Value;
        }

        Name = item.Name?.Value;
        foreach (var classification in item.CommodityClassification)
        {
            AddCommodityClassification(c => c.InitFromUbl(classification));
        }

        if (item.ClassifiedTaxCategory.Count > 0)
        {
            var category = item.ClassifiedTaxCategory[0];
            WithClassifiedTaxCategory(c =>
            {
                c.InitFromUbl(category);
                if (!Profile.TaxExemptionOfItemsAndAllowances)
                {
                    c.TaxExemptionReason = null;
                    c.TaxExemptionReasonCode = null;
                }
            });
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var prefix = Profile.ErrorPrefix("Item");
        var ok = TddBuilderChecks.Required(log, prefix, "Name", Name);
        if (Profile.ItemTaxCategoryRequired)
        {
            ok &= TddBuilderChecks.Required(log, prefix, "ClassifiedTaxCategory", ClassifiedTaxCategory);
        }

        return ok;
    }

    /// <inheritdoc/>
    protected override ItemType Create()
    {
        var item = new ItemType { Name = new NameType(Name!), CommodityClassification = [.. CommodityClassifications] };
        if (!string.IsNullOrEmpty(Description))
        {
            item.Description.Add(new DescriptionType(Description));
        }

        if (ClassifiedTaxCategory is not null)
        {
            item.ClassifiedTaxCategory.Add(ClassifiedTaxCategory);
        }

        return item;
    }
}
