using ClinicApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ClinicApp.Managers;

public class AnalyticsManager
{
    private readonly AppointmentManager _appointments;
    private readonly DoctorManager _doctors;
    private readonly PatientManager _patients;

    public AnalyticsManager(AppointmentManager appointments, DoctorManager doctors, PatientManager patients)
    {
        _appointments = appointments;
        _doctors = doctors;
        _patients = patients;
    }

    public IEnumerable<DoctorStats> ComputeDoctorStats()
    {
        Doctor[] doctors = _doctors.GetAll();
        Appointment[] appointments = _appointments.GetAll();

        return doctors.Select(d =>
        {
            Appointment[] docApps = appointments.Where(a => a.DoctorId == d.Id).ToArray();
            int count = docApps.Count();
            decimal revenue = docApps.Sum(a => a.GetCost());
            DateTime lastDate = docApps.Any() ? docApps.Max(a => a.DateTime) : DateTime.MinValue;
            return new DoctorStats(d.Id, d.FullName, count, revenue, lastDate);
        });
    }

    public IEnumerable<PatientStats> ComputePatientStats()
    {
        Patient[] patients = _patients.GetAll();
        Appointment[] appointments = _appointments.GetAll();

        return patients.Select(p =>
        {
            Appointment[] patApps = appointments.Where(a => a.PatientId == p.Id).ToArray();
            int count = patApps.Count();
            decimal spent = patApps.Sum(a => a.GetCost());
            DateTime lastDate = patApps.Any() ? patApps.Max(a => a.DateTime) : DateTime.MinValue;
            return new PatientStats(p.Id, p.FullName, count, spent, lastDate);
        });
    }
}