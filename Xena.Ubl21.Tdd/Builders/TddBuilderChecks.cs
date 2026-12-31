namespace Xena.Ubl21.Tdd.Builders;

/// <summary>Checks shared by the Tax Data Document builders.</summary>
public static class TddBuilderChecks
{
    /// <summary>
    /// Checks a participant identifier: present, of a valid scheme and value, and (when <paramref name="requiredIcd"/> is given) of that
    /// ISO 6523 ICD. Adds an error to <paramref name="log"/> for the first problem.
    /// </summary>
    /// <returns>Whether the identifier passed.</returns>
    public static bool CheckParticipant(TddBuildLog log, string prefix, string field, PeppolParticipantId? id, string? requiredIcd = null)
    {
        ArgumentNullException.ThrowIfNull(log);
        if (id is null)
        {
            log.Error($"{prefix}{field} is missing");
            return false;
        }

        if (!PeppolParticipantId.IsSchemeValid(id.Scheme))
        {
            log.Error($"{prefix}{field} identifier scheme '{id.Scheme}' is invalid");
            return false;
        }

        if (!PeppolParticipantId.IsValueValid(id.Scheme, id.Value))
        {
            log.Error($"{prefix}{field} identifier value '{id.Value}' is invalid for scheme '{id.Scheme}'");
            return false;
        }

        // The TDD writes the part before the colon as the scheme and the rest as the identifier: both must be there.
        if (string.IsNullOrEmpty(id.IdPart) || string.IsNullOrEmpty(id.SchemeIdPart))
        {
            log.Error($"{prefix}{field} identifier value '{id.Value}' must be of the form 'scheme:identifier'");
            return false;
        }

        if (requiredIcd is not null && id.SchemeIdPart != requiredIcd)
        {
            log.Error($"{prefix}{field} identifier value '{id.Value}' must use the {requiredIcd} identifier scheme");
            return false;
        }

        return true;
    }

    /// <summary>Adds an error <c>{field} is missing</c> when the text is empty.</summary>
    /// <returns>Whether the text is set.</returns>
    public static bool Required(TddBuildLog log, string prefix, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(log);
        if (string.IsNullOrEmpty(value))
        {
            log.Error($"{prefix}{field} is missing");
            return false;
        }

        return true;
    }

    /// <summary>Adds an error <c>{field} is missing</c> when the value is <c>null</c>.</summary>
    /// <returns>Whether the value is set.</returns>
    public static bool Required<TValue>(TddBuildLog log, string prefix, string field, TValue? value)
    {
        ArgumentNullException.ThrowIfNull(log);
        if (value is null)
        {
            log.Error($"{prefix}{field} is missing");
            return false;
        }

        return true;
    }

    /// <summary>
    /// A time as the XML schema takes it: milliseconds at most, and with its offset (UTC when it has none, as the TDD needs a time zone).
    /// </summary>
    public static XmlOffsetTime? WithMillisAndOffset(XmlOffsetTime? time)
    {
        if (time is not { } t)
        {
            return null;
        }

        var ticks = t.Time.Ticks - (t.Time.Ticks % TimeSpan.TicksPerMillisecond);
        return new XmlOffsetTime(new TimeOnly(ticks), t.Offset ?? TimeSpan.Zero);
    }

    /// <summary>The time of a date and time, as <see cref="WithMillisAndOffset"/>.</summary>
    public static XmlOffsetTime TimeOf(DateTimeOffset dateTime) =>
        WithMillisAndOffset(new XmlOffsetTime(TimeOnly.FromTimeSpan(dateTime.TimeOfDay), dateTime.Offset))!.Value;
}
