namespace Xena.Ubl21.CodeLists;

/// <summary>The code lists of UBL 2.1.</summary>
public static partial class Ubl21CodeLists
{
    /// <summary>
    /// The port codes (UN/LOCODE) of a function: the lists PortCode-2.1-air, -rail, -road… of UBL 2.1 are these subsets of
    /// <see cref="PortCode"/>.
    /// </summary>
    public static IEnumerable<CodeListEntry> PortCodesOf(PortFunction function)
    {
        var column = "function-" + function.ToString().ToLowerInvariant();
        return PortCode.Entries.Where(e => e[column] is not null);
    }
}
