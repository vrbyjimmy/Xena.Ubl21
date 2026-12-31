namespace Xena.Ubl21.CodeLists;

/// <summary>The functions of a UN/LOCODE location (the columns <c>function-*</c> of <see cref="Ubl21CodeLists.PortCode"/>).</summary>
public enum PortFunction
{
    /// <summary>Function not known (column function-unknown).</summary>
    Unknown,

    /// <summary>Port (function-port).</summary>
    Port,

    /// <summary>Rail terminal (function-rail).</summary>
    Rail,

    /// <summary>Road terminal (function-road).</summary>
    Road,

    /// <summary>Airport (function-air).</summary>
    Air,

    /// <summary>Postal exchange office (function-post).</summary>
    Post,

    /// <summary>Multimodal functions (function-multi).</summary>
    Multi,

    /// <summary>Fixed transport functions, e.g. an oil platform (function-fixed).</summary>
    Fixed,

    /// <summary>Border crossing (function-border).</summary>
    Border,
}
