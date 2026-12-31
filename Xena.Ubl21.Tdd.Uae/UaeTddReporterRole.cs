namespace Xena.Ubl21.Tdd.Uae;

/// <summary>The role of the party that reports (tns:ReporterRole). <see cref="UaeTddCodes"/> converts it to and from its code.</summary>
public enum UaeTddReporterRole
{
    /// <summary>The party, usually the seller, who issues and sends the reported document (an invoice or credit note). Code <c>01</c>.</summary>
    Sender,

    /// <summary>The party, usually the buyer, who has received the reported document (an invoice or credit note). Code <c>02</c>.</summary>
    Receiver,
}
