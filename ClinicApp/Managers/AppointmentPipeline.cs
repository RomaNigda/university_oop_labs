using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AppointmentPipeline
{
    private readonly AppointmentFilter filter;
    private readonly AppointmentProcessor processor;

    public AppointmentPipeline()
    {
        filter = new AppointmentFilter();
        processor = new AppointmentProcessor();
    }

    public AppointmentPipeline Filter(Func<Appointment, bool> predicate)
    {
        filter.Add(predicate);
        return this;
    }

    public AppointmentPipeline Then(Action<Appointment> action)
    {
        processor.Run(action);
        return this;
    }

    public int Execute(IEnumerable<Appointment> source)
    {
        Appointment[] filtered = filter.Apply(source).ToArray();
        processor.Execute(filtered);
        return filtered.Length;
    }

    public void Reset()
    {
        filter.Reset();
        processor.Clear();
    }
}
