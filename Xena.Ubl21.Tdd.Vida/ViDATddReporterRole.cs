namespace Xena.Ubl21.Tdd.Vida;

/// <summary>The role of the party that reports (pxs:ReporterRole). <see cref="ViDATddCodes"/> converts it to and from its code.</summary>
public enum ViDATddReporterRole
{
    /// <summary>The sender, who issues or sends the reported document (an invoice or credit note). Code <c>C2</c>.</summary>
    Sender,

    /// <summary>The receiver, who has received the reported document (an invoice or credit note). Code <c>C3</c>.</summary>
    Receiver,
}
