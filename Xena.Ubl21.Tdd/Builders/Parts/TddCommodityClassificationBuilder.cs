using Xena.Ubl21.CommonAggregateComponents;
using Xena.Ubl21.CommonBasicComponents;

namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>Builds a commodity classification of an item: the classification code, its list and list version.</summary>
public sealed class TddCommodityClassificationBuilder : TddPartBuilder<CommodityClassificationType>
{
    /// <summary>Makes a builder of a profile.</summary>
    public TddCommodityClassificationBuilder(TddPartProfile profile)
        : base(profile)
    {
    }

    /// <summary>The item classification code.</summary>
    public string? ItemClassification { get; set; }

    /// <summary>The list of <see cref="ItemClassification"/> (as <c>STI</c>).</summary>
    public string? ItemClassificationListId { get; set; }

    /// <summary>The version of the list; optional.</summary>
    public string? ItemClassificationListVersionId { get; set; }

    /// <summary>Takes the fields of a UBL commodity classification.</summary>
    public TddCommodityClassificationBuilder InitFromUbl(CommodityClassificationType classification)
    {
        ArgumentNullException.ThrowIfNull(classification);
        if (classification.ItemClassificationCode is { } code)
        {
            ItemClassification = code.Value;
            ItemClassificationListId = code.ListID;
            ItemClassificationListVersionId = code.ListVersionID;
        }

        return this;
    }

    /// <inheritdoc/>
    protected override bool Check(TddBuildLog log)
    {
        var prefix = Profile.ErrorPrefix("CommodityClassification");
        var ok = TddBuilderChecks.Required(log, prefix, "ItemClassification", ItemClassification);
        ok &= TddBuilderChecks.Required(log, prefix, "ItemClassificationListID", ItemClassificationListId);
        return ok;
    }

    /// <inheritdoc/>
    protected override CommodityClassificationType Create() => new()
    {
        ItemClassificationCode = new ItemClassificationCodeType(ItemClassification!)
        {
            ListID = ItemClassificationListId,
            ListVersionID = ItemClassificationListVersionId,
        },
    };
}
