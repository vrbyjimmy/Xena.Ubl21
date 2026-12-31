namespace Xena.Ubl21.Tdd.Builders;

/// <summary>
/// Collects the messages of the check of the required fields of a Tax Data Document builder: an error for every missing or invalid
/// field, a warning where the document can still be built. A builder passes its log on to the sub-builders it makes, so one log holds
/// the messages of the whole document.
/// </summary>
public sealed class TddBuildLog
{
    private readonly List<TddBuildMessage> _messages = [];

    /// <summary>Makes an empty log.</summary>
    public TddBuildLog()
    {
    }

    /// <summary>Makes an empty log that also passes every message to a listener (as a logger).</summary>
    /// <param name="listener">Called with every message as it is added.</param>
    public TddBuildLog(Action<TddBuildMessage> listener)
    {
        ArgumentNullException.ThrowIfNull(listener);
        Listener = listener;
    }

    /// <summary>Called with every message as it is added; <c>null</c> if none.</summary>
    public Action<TddBuildMessage>? Listener { get; set; }

    /// <summary>Every message, in the order they were added.</summary>
    public IReadOnlyList<TddBuildMessage> Messages => _messages;

    /// <summary>The messages of the severity error.</summary>
    public IEnumerable<TddBuildMessage> Errors => _messages.Where(m => m.Severity == TddBuildSeverity.Error);

    /// <summary>The messages of the severity warning.</summary>
    public IEnumerable<TddBuildMessage> Warnings => _messages.Where(m => m.Severity == TddBuildSeverity.Warning);

    /// <summary>Whether the log holds an error.</summary>
    public bool HasErrors => _messages.Any(m => m.Severity == TddBuildSeverity.Error);

    /// <summary>Adds an error.</summary>
    public void Error(string text) => Add(new TddBuildMessage(TddBuildSeverity.Error, text));

    /// <summary>Adds a warning.</summary>
    public void Warning(string text) => Add(new TddBuildMessage(TddBuildSeverity.Warning, text));

    /// <summary>Adds a message.</summary>
    public void Add(TddBuildMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _messages.Add(message);
        Listener?.Invoke(message);
    }

    /// <summary>Removes every message.</summary>
    public void Clear() => _messages.Clear();

    /// <inheritdoc/>
    public override string ToString() => string.Join(Environment.NewLine, _messages);
}
