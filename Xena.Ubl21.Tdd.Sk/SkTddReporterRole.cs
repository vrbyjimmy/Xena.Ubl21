namespace Xena.Ubl21.Tdd.Sk;

/// <summary>The role of the party that reports (pxs:ReporterRole). <see cref="SkTddCodes"/> converts it to and from its code.</summary>
public enum SkTddReporterRole
{
    /// <summary>The sender, who issues or sends the reported document (an invoice or credit note). Code <c>C2</c>.</summary>
    Sender,

    /// <summary>The receiver, who has received the reported document (an invoice or credit note). Code <c>C3</c>.</summary>
    Receiver,
}
