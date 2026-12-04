using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentProcessor
{
    private readonly List<Action<Appointment>> actions = new List<Action<Appointment>>();

    public AppointmentProcessor Run(Action<Appointment> action)
    {
        actions.Add(action);
        return this;
    }

    public AppointmentProcessor RunIf(
        Func<Appointment, bool> predicate,
        Action<Appointment> action)
    {
        actions.Add(appointment =>
        {
            if (predicate(appointment))
                action(appointment);
        });
        return this;
    }

    public AppointmentProcessor Combine(
        Action<Appointment> first,
        Action<Appointment> second)
    {
        actions.Add(appointment =>
        {
            first(appointment);
            second(appointment);
        });
        return this;
    }

    public void Execute(IEnumerable<Appointment> source)
    {
        foreach (Appointment appointment in source)
        {
            foreach (Action<Appointment> action in actions)
            {
                action(appointment);
            }
        }
    }

    public void Clear()
    {
        actions.Clear();
    }
}
