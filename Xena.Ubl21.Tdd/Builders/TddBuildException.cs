namespace Xena.Ubl21.Tdd.Builders;

/// <summary>Thrown by <see cref="TddBuilder{T}.BuildOrThrow"/> when a required field of a Tax Data Document is missing or invalid.</summary>
public sealed class TddBuildException : Exception
{
    /// <summary>Makes the exception of the messages of a check.</summary>
    public TddBuildException(string message, IReadOnlyList<TddBuildMessage> messages)
        : base(messages.Count == 0 ? message : message + Environment.NewLine + string.Join(Environment.NewLine, messages))
    {
        Messages = messages;
    }

    /// <summary>The messages of the check (errors and warnings).</summary>
    public IReadOnlyList<TddBuildMessage> Messages { get; }
}
