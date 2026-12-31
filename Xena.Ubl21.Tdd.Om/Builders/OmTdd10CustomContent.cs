namespace Xena.Ubl21.Tdd.Om.Builders;

/// <summary>A custom content of a reported transaction of the Oman TDD: an ID (upper case) and its value.</summary>
public sealed record OmTdd10CustomContent
{
    /// <summary>Makes a custom content.</summary>
    /// <exception cref="ArgumentException">The ID is empty or not all upper case, or the value is empty.</exception>
    public OmTdd10CustomContent(string id, string value)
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
