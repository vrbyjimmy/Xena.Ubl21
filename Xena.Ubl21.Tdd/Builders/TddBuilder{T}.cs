namespace Xena.Ubl21.Tdd.Builders;

/// <summary>
/// The base of the builders of the Tax Data Documents and of their parts: the fields are set (by hand, or from a UBL invoice or credit
/// note), <see cref="Build"/> checks the required ones and makes the object.
/// </summary>
/// <typeparam name="T">The type the builder makes.</typeparam>
public abstract class TddBuilder<T>
    where T : class
{
    private TddBuildLog _log = new();

    private readonly HashSet<string> _failedSlots = [];

    private int _failedListParts;

    /// <summary>
    /// The log that receives the messages of the check of the required fields when <see cref="Build"/> runs: an error for a missing
    /// or invalid field. Sub-builders made by a method of this builder (taking an <see cref="Action{T}"/>) get the log the builder has at
    /// that time, so set it before adding parts.
    /// </summary>
    public TddBuildLog Log
    {
        get => _log;
        set => _log = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>Whether every required field is set and valid. The messages go to <paramref name="log"/> (not to <see cref="Log"/>).</summary>
    /// <param name="log">Receives the messages; <c>null</c> to discard them.</param>
    public bool IsEveryRequiredFieldSet(TddBuildLog? log = null) => CheckAll(log ?? new TddBuildLog());

    /// <summary>
    /// Makes the object, or returns <c>null</c> when a required field is missing or invalid; the reasons are added to <see cref="Log"/>.
    /// </summary>
    public T? Build() => CheckAll(Log) ? Create() : null;

    /// <summary>
    /// Makes the object, or throws a <see cref="TddBuildException"/> naming each missing or invalid field: the messages of this check and
    /// those <see cref="Log"/> got before (as the reasons a part, such as the reported transaction, could not be built).
    /// </summary>
    public T BuildOrThrow()
    {
        var log = new TddBuildLog();
        if (!CheckAll(log))
        {
            var messages = Log.Messages.Concat(log.Messages).ToList();
            foreach (var message in log.Messages)
            {
                Log.Add(message);
            }

            throw new TddBuildException($"The {typeof(T).Name} can not be built: a required field is missing or invalid.", messages);
        }

        return Create();
    }

    /// <summary>Checks the required fields, adding a message to <paramref name="log"/> for each problem.</summary>
    /// <returns>Whether the object can be made.</returns>
    protected abstract bool Check(TddBuildLog log);

    /// <summary>Makes the object; called only after <see cref="Check"/> passed.</summary>
    protected abstract T Create();

    /// <summary>
    /// Configures a builder of a part by <see cref="Configure{TBuilder, TItem}"/> and builds it. A part that can not be built is left out
    /// (<c>null</c>), its reasons in <see cref="Log"/>, and this builder then fails its check too, so that no document is made without it.
    /// </summary>
    /// <param name="builder">The builder of the part.</param>
    /// <param name="configure">Sets the builder up.</param>
    /// <param name="slot">
    /// The public property that holds the part when there is one part of its kind (as the item of a line): a failed part counts while the
    /// property is empty, so building it again or setting the property replaces it. <c>null</c> for a part added to a list (as a line),
    /// whose failure stays: add the parts to a new builder then.
    /// </param>
    /// <param name="optional">
    /// Whether the part only adds information (a payment means, a billing reference, a commodity classification): one that can not be built
    /// is left out with its messages, as by phax, and does not fail this builder.
    /// </param>
    protected TItem? BuildPart<TBuilder, TItem>(TBuilder builder, Action<TBuilder> configure, string? slot = null, bool optional = false)
        where TBuilder : TddBuilder<TItem>
        where TItem : class
    {
        TItem? item;
        if (optional)
        {
            // its own log: the problems of an optional part are warnings of this builder
            ArgumentNullException.ThrowIfNull(configure);
            var partLog = new TddBuildLog();
            builder.Log = partLog;
            configure(builder);
            item = builder.Build();
            foreach (var message in partLog.Messages)
            {
                Log.Add(message with { Severity = TddBuildSeverity.Warning });
            }

            if (item is null)
            {
                Log.Warning($"Warning in {GetType().Name}: an optional {typeof(TItem).Name} could not be built and was left out");
            }

            return item;
        }

        item = Configure<TBuilder, TItem>(builder, configure).Build();
        if (slot is null)
        {
            _failedListParts += item is null ? 1 : 0;
        }
        else if (item is null)
        {
            _failedSlots.Add(slot);
        }
        else
        {
            _failedSlots.Remove(slot);
        }

        return item;
    }

    /// <summary>Makes a sub-builder, gives it this builder's log and lets <paramref name="configure"/> set it up.</summary>
    protected TBuilder Configure<TBuilder, TItem>(TBuilder builder, Action<TBuilder> configure)
        where TBuilder : TddBuilder<TItem>
        where TItem : class
    {
        ArgumentNullException.ThrowIfNull(configure);
        builder.Log = Log;
        configure(builder);
        return builder;
    }

    private bool CheckAll(TddBuildLog log)
    {
        var ok = Check(log);
        // a failed part of a slot counts while its property is still empty (set later by hand or by building it again, it is there)
        var failed = _failedListParts + _failedSlots.Count(slot => GetType().GetProperty(slot)?.GetValue(this) is null);
        if (failed > 0)
        {
            log.Error($"Error in {GetType().Name}: {failed} part(s) could not be built and were left out (see the messages logged when they were added)");
            ok = false;
        }

        return ok;
    }
}
