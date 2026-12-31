using System.Xml;

namespace Xena.Ubl21;

/// <summary>A kind of document: its root element, the class it is read into and its schema.</summary>
public abstract class UblDocumentType
{
    private protected UblDocumentType(string localName, string namespaceUri, string schema, IEnumerable<string>? imports)
    {
        LocalName = localName;
        NamespaceUri = namespaceUri;
        Schema = new Uri(schema);
        Imports = imports is null ? [] : [.. imports.Select(i => new Uri(i))];
        Schemas = [.. Imports, Schema];
    }

    /// <summary>The local name of the root element (e.g. Invoice).</summary>
    public string LocalName { get; }

    /// <summary>The namespace of the root element.</summary>
    public string NamespaceUri { get; }

    /// <summary>The name of the root element.</summary>
    public XmlQualifiedName RootElement => new(LocalName, NamespaceUri);

    /// <summary>The schema of the document (a <c>xena-schema:</c> URI of a schema embedded in the library).</summary>
    public Uri Schema { get; }

    /// <summary>
    /// The schemas loaded before <see cref="Schema"/>: those of the namespaces it imports without a <c>schemaLocation</c>
    /// (e.g. the UBL components of a schema built on UBL). Empty for the documents of UBL itself.
    /// </summary>
    public IReadOnlyList<Uri> Imports { get; }

    /// <summary>All the schemas the document is validated by: <see cref="Imports"/>, then <see cref="Schema"/>.</summary>
    public IReadOnlyList<Uri> Schemas { get; }

    /// <summary>The class the document is read into.</summary>
    public abstract Type ImplementationType { get; }

    /// <summary>Makes an empty object of the class.</summary>
    public abstract UblObject CreateInstance();

    /// <summary>Reads a document of this type with a new marshaller of the schemas.</summary>
    public abstract UblObject Read(Stream stream, UblSchemaProvider schemas, bool useSchema = true);

    /// <summary>Writes a document of this type with a new marshaller of the schemas.</summary>
    public abstract void Write(UblObject document, Stream stream, UblSchemaProvider schemas, bool useSchema = true);

    /// <summary>Validates the XML of a stream by the schemas of this document type; an empty list if it is valid.</summary>
    public abstract IReadOnlyList<UblValidationError> Validate(Stream stream, UblSchemaProvider schemas);

    /// <summary>The document type of the root element of the XML (the stream is read only up to its root element).</summary>
    public static XmlQualifiedName ReadRootElement(Stream stream)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var reader = XmlReader.Create(stream, settings);
        reader.MoveToContent();
        return new XmlQualifiedName(reader.LocalName, reader.NamespaceURI);
    }

    /// <inheritdoc/>
    public override string ToString() => LocalName;
}
