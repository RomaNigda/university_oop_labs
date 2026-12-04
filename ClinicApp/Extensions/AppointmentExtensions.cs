using ClinicApp.Enums;
using ClinicApp.Models;

namespace ClinicApp.Extensions;

public static class AppointmentExtensions
{
    public static IEnumerable<Appointment> Unpaid(this IEnumerable<Appointment> source)
    {
        return source.Where(appointment => !appointment.IsPaid && appointment.Status != AppointmentStatus.Cancelled);
    }

    public static IEnumerable<Appointment> Upcoming(this IEnumerable<Appointment> source)
    {
        return source.Where(appointment => appointment.IsUpcoming);
    }

    public static IEnumerable<Appointment> ByDoctor(this IEnumerable<Appointment> source, int doctorId)
    {
        return source.Where(appointment => appointment.DoctorId == doctorId);
    }

    public static IEnumerable<Appointment> ByPatient(this IEnumerable<Appointment> source, int patientId)
    {
        return source.Where(appointment => appointment.PatientId == patientId);
    }

    public static IEnumerable<Appointment> Overdue(this IEnumerable<Appointment> source)
    {
        return source.Where(appointment =>
            appointment.ScheduledAt < DateTime.Now &&
            appointment.Status != AppointmentStatus.Cancelled &&
            !appointment.IsPaid);
    }

    public static IEnumerable<Appointment> CostAbove(this IEnumerable<Appointment> source, decimal minCost)
    {
        return source.Where(appointment => appointment.GetCost() > minCost);
    }

    public static decimal TotalCost(this IEnumerable<Appointment> source)
    {
        return source.Sum(appointment => appointment.GetCost());
    }
}
