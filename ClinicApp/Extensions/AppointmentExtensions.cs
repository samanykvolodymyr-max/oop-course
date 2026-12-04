using ClinicApp.Enums;
using ClinicApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClinicApp.Extensions;

public static class AppointmentExtensions
{
    public static IEnumerable<Appointment> Unpaid(this IEnumerable<Appointment> source)
    {
        return source.Where(a => !a.IsPaid && !a.IsCancelled);
    }

    public static IEnumerable<Appointment> Upcoming(this IEnumerable<Appointment> source)
    {
        return source.Where(a => a.Status == AppointmentStatus.Scheduled && a.DateTime > DateTime.Now);
    }

    public static IEnumerable<Appointment> ByDoctor(this IEnumerable<Appointment> source, int doctorId)
    {
        return source.Where(a => a.DoctorId == doctorId);
    }

    public static IEnumerable<Appointment> ByPatient(this IEnumerable<Appointment> source, int patientId)
    {
        return source.Where(a => a.PatientId == patientId);
    }

    public static IEnumerable<Appointment> Overdue(this IEnumerable<Appointment> source)
    {
        return source.Where(a => a.DateTime < DateTime.Now && !a.IsCancelled && !a.IsPaid);
    }

    public static IEnumerable<Appointment> CostAbove(this IEnumerable<Appointment> source, decimal minCost)
    {
        return source.Where(a => a.GetCost() > minCost);
    }

    public static decimal TotalCost(this IEnumerable<Appointment> source)
    {
        return source.Sum(a => a.GetCost());
    }
}