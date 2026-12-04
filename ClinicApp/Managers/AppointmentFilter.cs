using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentFilter
{
    private Func<Appointment, bool>? combinedPredicate;

    public AppointmentFilter()
    {
        combinedPredicate = null;
    }

    public AppointmentFilter Add(Func<Appointment, bool> predicate)
    {
        Func<Appointment, bool>? previousPredicate = combinedPredicate;
        if (previousPredicate == null)
        {
            combinedPredicate = predicate;
        }
        else
        {
            combinedPredicate = appointment =>
                previousPredicate(appointment) && predicate(appointment);
        }
        return this;
    }

    public AppointmentFilter And(Func<Appointment, bool> predicate)
    {
        return Add(predicate);
    }

    public AppointmentFilter Or(Func<Appointment, bool> predicate)
    {
        Func<Appointment, bool>? previousPredicate = combinedPredicate;
        if (previousPredicate == null)
        {
            combinedPredicate = predicate;
        }
        else
        {
            combinedPredicate = appointment =>
                previousPredicate(appointment) || predicate(appointment);
        }
        return this;
    }

    public AppointmentFilter Negate()
    {
        Func<Appointment, bool>? previousPredicate = combinedPredicate;
        if (previousPredicate != null)
        {
            combinedPredicate = appointment => !previousPredicate(appointment);
        }
        return this;
    }

    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        if (combinedPredicate == null)
            return source;

        return source.Where(combinedPredicate);
    }

    public void Reset()
    {
        combinedPredicate = null;
    }
}
