namespace Xena.Ubl21;

/// <summary>The documents of UBL 2.1.</summary>
public static partial class Ubl21DocumentTypes
{
    private static readonly Lazy<Dictionary<(string, string), UblDocumentType>> ByRoot =
        new(() => All.ToDictionary(t => (t.LocalName, t.NamespaceUri)));

    private static readonly Lazy<Dictionary<Type, UblDocumentType>> ByType =
        new(() => All.ToDictionary(t => t.ImplementationType));

    /// <summary>
    /// An XML Signature (<c>ds:Signature</c>) as its own document, e.g. the detached signature of a UBL document.
    /// Not one of <see cref="All"/>.
    /// </summary>
    public static readonly UblDocumentType<XmlDsig.SignatureType> XmlSignature =
        new("Signature", Ubl21Namespaces.Ds, "xena-schema://ubl21/common/UBL-xmldsig-core-schema-2.1.xsd", () => new XmlDsig.SignatureType());

    /// <summary>
    /// The signatures of a UBL document (<c>sig:UBLDocumentSignatures</c>), the content of the UBL extension of a signed document.
    /// Not one of <see cref="All"/>.
    /// </summary>
    public static readonly UblDocumentType<CommonSignatureComponents.UBLDocumentSignaturesType> DocumentSignatures =
        new("UBLDocumentSignatures", Ubl21Namespaces.Sig, "xena-schema://ubl21/common/UBL-CommonSignatureComponents-2.1.xsd", () => new CommonSignatureComponents.UBLDocumentSignaturesType());

    /// <summary>The document of the root element, null if it is not a UBL 2.1 document.</summary>
    public static UblDocumentType? FromRootElement(string localName, string namespaceUri) =>
        ByRoot.Value.GetValueOrDefault((localName, namespaceUri));

    /// <summary>The document read into the class, null if it is not the class of a UBL 2.1 document.</summary>
    public static UblDocumentType? FromImplementationType(Type type) => ByType.Value.GetValueOrDefault(type);
}
