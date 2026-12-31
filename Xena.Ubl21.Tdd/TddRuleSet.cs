using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using Xena.Schematron;

namespace Xena.Ubl21.Tdd;

/// <summary>
/// One official set of validation artefacts of a Peppol Tax Data Document: the XML schema of the TDD and the Schematron files a TDD
/// is checked by, in order. The Schematron files are compiled the first time they are used and kept; a rule set may validate from
/// several threads at once.
/// </summary>
public sealed class TddRuleSet
{
    private readonly Assembly _assembly;
    private readonly string _resourcePrefix;
    private readonly Lazy<IReadOnlyList<SchematronSchema>> _schematrons;

    /// <summary>Makes a rule set whose Schematron files are embedded resources of an assembly.</summary>
    /// <param name="id">The id, as <c>vida-1.1.0</c>.</param>
    /// <param name="name">The name, as <c>Peppol ViDA Pilot Tax Data Document</c>.</param>
    /// <param name="version">The version of the rules, as <c>1.1.0</c>.</param>
    /// <param name="documentType">The TDD document the XML schema of the rule set describes.</param>
    /// <param name="schemas">The provider of the XML schemas of <paramref name="documentType"/>.</param>
    /// <param name="assembly">The assembly the Schematron files are embedded in.</param>
    /// <param name="resourcePrefix">The prefix of the logical names of the embedded Schematron files (as <c>Xena.Ubl21.Tdd.Vida.Rules/</c>).</param>
    /// <param name="files">The Schematron files, in the order they are evaluated, as paths under <paramref name="resourcePrefix"/>.</param>
    /// <param name="validFrom">The day the rules are mandatory from, if the publisher set one.</param>
    /// <param name="deprecated">Whether a newer version replaces the rules (kept to validate older documents).</param>
    public TddRuleSet(
        string id,
        string name,
        string version,
        UblDocumentType documentType,
        UblSchemaProvider schemas,
        Assembly assembly,
        string resourcePrefix,
        IReadOnlyList<string> files,
        DateOnly? validFrom = null,
        bool deprecated = false)
    {
        Id = id;
        Name = name;
        Version = version;
        DocumentType = documentType;
        SchemaProvider = schemas;
        _assembly = assembly;
        _resourcePrefix = resourcePrefix;
        Files = files;
        ValidFrom = validFrom;
        Deprecated = deprecated;
        _schematrons = new Lazy<IReadOnlyList<SchematronSchema>>(() => [.. Files.Select(Load)], LazyThreadSafetyMode.ExecutionAndPublication);
    }

    /// <summary>The id, as <c>vida-1.1.0</c> or <c>uae-1.0.5</c>.</summary>
    public string Id { get; }

    /// <summary>The name, as <c>Peppol ViDA Pilot Tax Data Document</c>.</summary>
    public string Name { get; }

    /// <summary>The version of the rules, as <c>1.1.0</c>.</summary>
    public string Version { get; }

    /// <summary>The TDD document the XML schema of the rule set describes.</summary>
    public UblDocumentType DocumentType { get; }

    /// <summary>The provider of the XML schemas of <see cref="DocumentType"/>.</summary>
    public UblSchemaProvider SchemaProvider { get; }

    /// <summary>The embedded Schematron files, in the order they are evaluated (as <c>1.1.0/Peppol-ViDA-TDD.sch</c>).</summary>
    public IReadOnlyList<string> Files { get; }

    /// <summary>The day the rules are mandatory from, if the publisher set one; <c>null</c> otherwise.</summary>
    public DateOnly? ValidFrom { get; }

    /// <summary>Whether a newer version replaces the rules (they are kept to validate older documents).</summary>
    public bool Deprecated { get; }

    /// <summary>The compiled Schematron files of <see cref="Files"/>.</summary>
    public IReadOnlyList<SchematronSchema> Schematrons => _schematrons.Value;

    /// <summary>Opens an embedded Schematron file of <see cref="Files"/> (the official file, as published).</summary>
    public Stream OpenFile(string file)
    {
        ArgumentNullException.ThrowIfNull(file);
        // The logical names have the directory separator of the machine that built the assembly
        var wanted = (_resourcePrefix + file).Replace('\\', '/');
        var name = _assembly.GetManifestResourceNames().FirstOrDefault(n => n.Replace('\\', '/') == wanted);
        return (name is null ? null : _assembly.GetManifestResourceStream(name))
               ?? throw new ArgumentException($"The file {file} is not embedded.", nameof(file));
    }

    /// <summary>
    /// Validates a TDD: first by its XML schema, then, if the schema finds no error, by every Schematron file of the rule set.
    /// </summary>
    /// <param name="xml">The XML of the TDD (read whole into memory).</param>
    /// <param name="options">The options of the Schematron validation.</param>
    /// <param name="cancellationToken">Cancels the validation.</param>
    public TddValidationResult Validate(Stream xml, SchematronValidationOptions? options = null, CancellationToken cancellationToken = default) =>
        // On the thread pool: no synchronization context of the caller (a UI thread) is waited for
        Task.Run(() => ValidateAsync(xml, options, cancellationToken), cancellationToken).GetAwaiter().GetResult();

    /// <summary>Validates a TDD read from a file, see <see cref="Validate(Stream, SchematronValidationOptions?, CancellationToken)"/>.</summary>
    public TddValidationResult Validate(string path, SchematronValidationOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var stream = File.OpenRead(path);
        return Validate(stream, options, cancellationToken);
    }

    /// <summary>Validates a TDD given as XML text, see <see cref="Validate(Stream, SchematronValidationOptions?, CancellationToken)"/>.</summary>
    public TddValidationResult ValidateString(string xml, SchematronValidationOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(xml);

        // The text is already decoded: an encoding its XML declaration names is not applied again
        var stream = new MemoryStream();
        using (var reader = XmlReader.Create(new StringReader(xml), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
        using (var writer = XmlWriter.Create(stream, new XmlWriterSettings { Encoding = new System.Text.UTF8Encoding(false) }))
        {
            // From the root element: the declaration of the text (and comments before the root) are left out
            reader.MoveToContent();
            writer.WriteNode(reader, true);
        }

        stream.Position = 0;
        return Validate(stream, options, cancellationToken);
    }

    /// <summary>Validates a TDD made in code: it is written (without the schema check) and the XML is validated.</summary>
    public TddValidationResult Validate(UblObject document, SchematronValidationOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(document);
        if (!DocumentType.ImplementationType.IsInstanceOfType(document))
        {
            throw new ArgumentException($"The rule set {Id} validates a {DocumentType.ImplementationType}, not a {document.GetType()}.", nameof(document));
        }

        var stream = new MemoryStream();
        DocumentType.Write(document, stream, SchemaProvider, useSchema: false);
        stream.Position = 0;
        return Validate(stream, options, cancellationToken);
    }

    /// <summary>Validates a TDD, see <see cref="Validate(Stream, SchematronValidationOptions?, CancellationToken)"/>.</summary>
    public async Task<TddValidationResult> ValidateAsync(Stream xml, SchematronValidationOptions? options = null, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var buffer = new MemoryStream();
        await xml.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);

        buffer.Position = 0;
        var schemaErrors = DocumentType.Validate(buffer, SchemaProvider);
        if (schemaErrors.Any(e => e.Severity == System.Xml.Schema.XmlSeverityType.Error))
        {
            return new TddValidationResult(this, schemaErrors, []);
        }

        buffer.Position = 0;
        XDocument document;
        using (var reader = XmlReader.Create(buffer, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
        {
            document = XDocument.Load(reader, LoadOptions.SetLineInfo);
        }

        var node = Xena.XPath.Xdm.XdmParser.Parse(document);
        var results = new List<SchematronResult>();
        foreach (var schematron in Schematrons)
        {
            results.Add(await schematron.ValidateAsync(node, options, cancellationToken).ConfigureAwait(false));
        }

        return new TddValidationResult(this, schemaErrors, results);
    }

    /// <inheritdoc/>
    public override string ToString() => $"{Name} {Version} ({Id})";

    /// <summary>
    /// The rule set in force on a day: of those not <see cref="Deprecated"/> whose <see cref="ValidFrom"/> (if any) is not after the
    /// day, the one of the highest version; <c>null</c> if there is none.
    /// </summary>
    /// <param name="ruleSets">The rule sets of one kind of TDD.</param>
    /// <param name="on">The day.</param>
    public static TddRuleSet? InForce(IEnumerable<TddRuleSet> ruleSets, DateOnly on)
    {
        ArgumentNullException.ThrowIfNull(ruleSets);
        return ruleSets
            .Where(r => !r.Deprecated && (r.ValidFrom is null || r.ValidFrom <= on))
            .MaxBy(r => System.Version.Parse(r.Version));
    }

    private SchematronSchema Load(string file)
    {
        using var stream = OpenFile(file);
        return SchematronSchema.Load(stream);
    }
}
