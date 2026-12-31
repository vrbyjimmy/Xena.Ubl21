namespace Xena.Ubl21.Tdd.Builders.Parts;

/// <summary>The base of the builders of the parts of a reported document: they share a <see cref="TddPartProfile"/>.</summary>
/// <typeparam name="T">The type the builder makes.</typeparam>
public abstract class TddPartBuilder<T> : TddBuilder<T>
    where T : class
{
    /// <summary>Makes a builder of a profile.</summary>
    protected TddPartBuilder(TddPartProfile profile)
    {
        Profile = profile ?? throw new ArgumentNullException(nameof(profile));
    }

    /// <summary>The profile of the TDD the part belongs to.</summary>
    public TddPartProfile Profile { get; }
}
