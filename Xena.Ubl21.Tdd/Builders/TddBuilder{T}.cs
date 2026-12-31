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
    public bool IsEveryRequiredFieldSet(TddBuildLog? log = null) => Check(log ?? new TddBuildLog());

    /// <summary>
    /// Makes the object, or returns <c>null</c> when a required field is missing or invalid; the reasons are added to <see cref="Log"/>.
    /// </summary>
    public T? Build() => Check(Log) ? Create() : null;

    /// <summary>
    /// Makes the object, or throws a <see cref="TddBuildException"/> naming each missing or invalid field: the messages of this check and
    /// those <see cref="Log"/> got before (as the reasons a part, such as the reported transaction, could not be built).
    /// </summary>
    public T BuildOrThrow()
    {
        var log = new TddBuildLog();
        if (!Check(log))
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
}
