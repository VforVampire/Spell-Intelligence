using System.Globalization;

namespace SpellIntelligence;

internal sealed class MissionClockPresentation
{
    private ClockStatus status = ClockStatus.Unavailable;
    private long lifecycle;
    private long? completedSeconds;

    public string? Text { get; private set; }

    public bool Apply(ClockSnapshot snapshot)
    {
        long? next = snapshot.Status == ClockStatus.Available &&
                     snapshot.Seconds is float seconds &&
                     float.IsFinite(seconds) && seconds >= 0 && (double)seconds < 9223372036854775808d
            ? (long)seconds
            : null;
        if (status == snapshot.Status && lifecycle == snapshot.Lifecycle && completedSeconds == next)
            return false;

        status = snapshot.Status;
        lifecycle = snapshot.Lifecycle;
        completedSeconds = next;
        Text = next is long whole
            ? string.Create(CultureInfo.InvariantCulture, $"{whole / 60:00}:{whole % 60:00}")
            : null;
        return true;
    }
}
