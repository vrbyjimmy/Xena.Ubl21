using System.Globalization;
using Xena.Ubl21.Tdd.Builders;

namespace Xena.Ubl21.Tdd.Vida.Builders;

/// <summary>
/// The UUID of an invoice or credit note reported by a ViDA TDD: a UUID of version 5 of the namespace <see cref="Namespace"/> and the
/// text "seller VAT identifier, type code, ID, issue date (yyyy-MM-dd)", each part trimmed (an empty one for <c>null</c>), separated by
/// one space.
/// </summary>
public static class ViDAInvoiceUuid
{
    /// <summary>The namespace of the UUIDs of Peppol ViDA.</summary>
    public static readonly Guid Namespace = new("e0bc4ac8-b025-46e5-a76d-0c893fc3027e");

    /// <summary>The text the UUID is made of.</summary>
    public static string Input(string? sellerVatId, string? documentTypeCode, string? id, DateOnly? issueDate) =>
        string.Join(' ', sellerVatId?.Trim() ?? string.Empty, documentTypeCode?.Trim() ?? string.Empty, id?.Trim() ?? string.Empty,
            issueDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty);

    /// <summary>The UUID of the parts of <see cref="Input"/>.</summary>
    public static Guid Of(string? sellerVatId, string? documentTypeCode, string? id, DateOnly? issueDate) =>
        Uuid5.FromUtf8(Namespace, Input(sellerVatId, documentTypeCode, id, issueDate));
}
