namespace Xena.Ubl21.Tdd.Builders;

/// <summary>
/// A Peppol participant identifier: a scheme (as <c>iso6523-actorid-upis</c>) and a value (as <c>0235:1234567890</c>, the ISO 6523 ICD,
/// a colon and the identifier). <see cref="IsValid"/> checks it as the Peppol Policy for use of Identifiers does.
/// </summary>
/// <param name="Scheme">The identifier scheme.</param>
/// <param name="Value">The value: for <see cref="DefaultScheme"/> the ICD of 4 digits, a colon and the identifier.</param>
public sealed record PeppolParticipantId(string Scheme, string Value)
{
    /// <summary>The scheme of every Peppol participant identifier: <c>iso6523-actorid-upis</c>.</summary>
    public const string DefaultScheme = "iso6523-actorid-upis";

    /// <summary>The longest value: 4 + 1 + 130 characters.</summary>
    public const int MaxValueLength = 4 + 1 + 130;

    private const int MaxSchemeLength = 25;

    /// <summary>
    /// The identifier of the <see cref="DefaultScheme"/> and the value (lower case, as Peppol compares the values of this scheme without
    /// case); <c>null</c> if the value is not valid.
    /// </summary>
    public static PeppolParticipantId? WithDefaultScheme(string? value) => Create(DefaultScheme, value);

    /// <summary>The identifier of a scheme and a value; <c>null</c> if either is not valid.</summary>
    public static PeppolParticipantId? Create(string? scheme, string? value)
    {
        if (!IsSchemeValid(scheme) || !IsValueValid(scheme, value))
        {
            return null;
        }

        // The scheme is compared without case (as Peppol does); the default one is kept in lower case, with its value.
        return string.Equals(scheme, DefaultScheme, StringComparison.OrdinalIgnoreCase)
            ? new PeppolParticipantId(DefaultScheme, value!.ToLowerInvariant())
            : new PeppolParticipantId(scheme!, value!);
    }

    /// <summary>
    /// The identifier of its URI form <c>scheme::value</c> (as <c>iso6523-actorid-upis::0235:1234567890</c>); <c>null</c> if it is not
    /// of that form or not valid.
    /// </summary>
    public static PeppolParticipantId? Parse(string? uri)
    {
        var separator = uri?.IndexOf("::", StringComparison.Ordinal) ?? -1;
        return separator <= 0 ? null : Create(uri![..separator], uri[(separator + 2)..]);
    }

    /// <summary>Whether a participant identifier scheme is valid: up to 25 characters of the form <c>abc-def-ghi</c> (letters and digits).</summary>
    public static bool IsSchemeValid(string? scheme)
    {
        if (string.IsNullOrEmpty(scheme) || scheme.Length > MaxSchemeLength)
        {
            return false;
        }

        var parts = scheme.ToLowerInvariant().Split('-');
        return parts.Length == 3 && parts.All(p => p.Length > 0 && p.All(c => c is (>= 'a' and <= 'z') or (>= '0' and <= '9')));
    }

    /// <summary>
    /// Whether a participant identifier value is valid for a scheme: 1 to 135 characters; for <see cref="DefaultScheme"/> 4 digits, a
    /// colon and at least one of the letters, digits and <c>- . _ ~</c>.
    /// </summary>
    public static bool IsValueValid(string? scheme, string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Length > MaxValueLength)
        {
            return false;
        }

        if (!string.Equals(scheme, DefaultScheme, StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // Peppol Policy for use of Identifiers 4.4.0, POLICY 1: letters, digits, '-', '.', '_' and '~' only, 1 to 130 after the ICD.
        return value.Length >= 6 && value[..4].All(char.IsAsciiDigit) && value[4] == ':' &&
            value[5..].All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '.' or '_' or '~');
    }

    /// <summary>Whether the scheme and the value are valid.</summary>
    public bool IsValid => IsSchemeValid(Scheme) && IsValueValid(Scheme, Value);

    /// <summary>The part of the value before the first colon (the ISO 6523 ICD for <see cref="DefaultScheme"/>), or the whole value.</summary>
    public string SchemeIdPart
    {
        get
        {
            var colon = Value.IndexOf(':', StringComparison.Ordinal);
            return colon < 0 ? Value : Value[..colon];
        }
    }

    /// <summary>The part of the value after the first colon (the identifier itself), or <c>null</c> if it has no colon.</summary>
    public string? IdPart
    {
        get
        {
            var colon = Value.IndexOf(':', StringComparison.Ordinal);
            return colon < 0 ? null : Value[(colon + 1)..];
        }
    }

    /// <summary>The URI form <c>scheme::value</c>.</summary>
    public string Uri => Scheme + "::" + Value;

    /// <inheritdoc/>
    public override string ToString() => Uri;
}
