namespace Xena.Ubl21.Tdd.Vida;

/// <summary>
/// The XML schemas of the TDD embedded in this library (root <c>tdd-vida</c>), with those of UBL 2.1 they are built on (root
/// <c>ubl21</c> of <see cref="Ubl21Schemas"/>).
/// </summary>
public static class ViDATddSchemas
{
    /// <summary>The name of the root of the TDD schemas.</summary>
    public const string Root = "tdd-vida";

    /// <summary>The provider of the TDD schemas and of the UBL 2.1 schemas.</summary>
    public static UblSchemaProvider Instance { get; } =
        new UblSchemaProvider(Ubl21Schemas.Instance).AddRoot(Root, typeof(ViDATddSchemas).Assembly, "Xena.Ubl21.Tdd.Vida.Schemas/");
}
