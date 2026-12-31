using System.Security.Cryptography;
using System.Text;

namespace Xena.Ubl21.Tdd.Builders;

/// <summary>Name-based UUIDs of version 5 (SHA-1, RFC 9562), as the Tax Data Documents use for the UUID of a reported document.</summary>
public static class Uuid5
{
    /// <summary>The UUID of version 5 of a namespace and the UTF-8 bytes of a name.</summary>
    public static Guid FromUtf8(Guid namespaceId, string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return Create(namespaceId, Encoding.UTF8.GetBytes(name));
    }

    /// <summary>The UUID of version 5 of a namespace and the bytes of a name.</summary>
    public static Guid Create(Guid namespaceId, ReadOnlySpan<byte> name)
    {
        var input = new byte[16 + name.Length];
        namespaceId.TryWriteBytes(input, bigEndian: true, out _);
        name.CopyTo(input.AsSpan(16));
        var hash = SHA1.HashData(input);
        var bytes = hash.AsSpan(0, 16);
        bytes[6] = (byte)((bytes[6] & 0x0F) | 0x50);
        bytes[8] = (byte)((bytes[8] & 0x3F) | 0x80);
        return new Guid(bytes, bigEndian: true);
    }
}
