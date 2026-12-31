namespace Xena.Ubl21;

/// <summary>The OASIS UBL 2.1 schemas embedded in this library (root <c>ubl21</c>: folders <c>common</c> and <c>maindoc</c>).</summary>
public static class Ubl21Schemas
{
    /// <summary>The name of the root of the UBL 2.1 schemas.</summary>
    public const string Root = "ubl21";

    /// <summary>The provider of the UBL 2.1 schemas.</summary>
    public static UblSchemaProvider Instance { get; } =
        new UblSchemaProvider().AddRoot(Root, typeof(Ubl21Schemas).Assembly, "Xena.Ubl21.Schemas/");

    /// <summary>The URI of a UBL 2.1 schema, e.g. <c>common/UBL-CommonAggregateComponents-2.1.xsd</c>.</summary>
    public static Uri SchemaUri(string path) => UblSchemaProvider.SchemaUri(Root, path);

    /// <summary>The schema of the common aggregate components.</summary>
    public static Uri CommonAggregateComponents => SchemaUri("common/UBL-CommonAggregateComponents-2.1.xsd");

    /// <summary>The schema of the common basic components.</summary>
    public static Uri CommonBasicComponents => SchemaUri("common/UBL-CommonBasicComponents-2.1.xsd");

    /// <summary>The schema of the common extension components.</summary>
    public static Uri CommonExtensionComponents => SchemaUri("common/UBL-CommonExtensionComponents-2.1.xsd");

    /// <summary>The schema of the common signature components (the UBL signature extension).</summary>
    public static Uri CommonSignatureComponents => SchemaUri("common/UBL-CommonSignatureComponents-2.1.xsd");

    /// <summary>The schema of the unqualified data types.</summary>
    public static Uri UnqualifiedDataTypes => SchemaUri("common/UBL-UnqualifiedDataTypes-2.1.xsd");

    /// <summary>The schema of the qualified data types.</summary>
    public static Uri QualifiedDataTypes => SchemaUri("common/UBL-QualifiedDataTypes-2.1.xsd");
}
