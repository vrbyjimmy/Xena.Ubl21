using System.Xml;

namespace Xena.Ubl.CodeGen;

/// <summary>Resolves file URIs only: a schema on the web is never downloaded.</summary>
internal sealed class LocalFileResolver : XmlUrlResolver
{
    public override object? GetEntity(Uri absoluteUri, string? role, Type? ofObjectToReturn) =>
        absoluteUri.IsFile
            ? base.GetEntity(absoluteUri, role, ofObjectToReturn)
            : throw new FileNotFoundException($"{absoluteUri} is not found locally.");
}
