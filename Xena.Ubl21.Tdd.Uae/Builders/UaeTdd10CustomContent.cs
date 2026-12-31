namespace Xena.Ubl21.Tdd.Uae.Builders;

/// <summary>A custom content of a reported transaction of the UAE TDD: an ID (upper case, as <c>BTAE-20</c>) and its value.</summary>
public sealed record UaeTdd10CustomContent
{
    /// <summary>Makes a custom content.</summary>
    /// <exception cref="ArgumentException">The ID is empty or not all upper case, or the value is empty.</exception>
    public UaeTdd10CustomContent(string id, string value)
    {
        ArgumentException.ThrowIfNullOrEmpty(id);
        ArgumentException.ThrowIfNullOrEmpty(value);
        if (id != id.ToUpperInvariant())
        {
            throw new ArgumentException($"ID '{id}' must be all uppercase", nameof(id));
        }

        Id = id;
        Value = value;
    }

    /// <summary>The ID.</summary>
    public string Id { get; }

    /// <summary>The value.</summary>
    public string Value { get; }
}
