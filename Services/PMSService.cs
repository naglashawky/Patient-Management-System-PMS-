using oop_Task.Enums;
using oop_Task.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_Task.Services;
public class PMSService
{
    private List<Patient> Patients = new List<Patient>();
    private List<Doctor> Doctors = new List<Doctor>();
    private List<Appointment> Appointments = new List<Appointment>();
    private List<MedicalRecord> MedicalRecords = new List<MedicalRecord>();

    public void AddPatient(Patient p)
    {
        Patients.Add(p);
    }
    public void UpdatePatient(int id, Patient up)
    {
        var p = Patients.FirstOrDefault(p => p.Id == id);
        if (p != null)
        {
            p.FirstName = up.FirstName;
            p.LastName = up.LastName;
            p.Address = up.Address;
            p.Age = up.Age;
            p.Gender = up.Gender;
            p.Phone = up.Phone;
            p.BloodType = up.BloodType;
        }
    }
    public void DeletePatient(int id)
    {
        var p = Patients.FirstOrDefault(p => p.Id == id);
        if (p != null)
        {
            Patients.Remove(p);
        }

    }

    public Patient SearchPatient(int id)
    {
        return Patients.FirstOrDefault(p => p.Id == id);
    }
    public void AddAppointment(Appointment app)
    {
        Appointments.Add(app);
    }
    public void UpdateAppointmentStatus(int id, AppointmentStatus status)
    {
        var app = Appointments.FirstOrDefault(x => x.id == id);
        if (app != null)
        {
            app.Status = status;
        }
    }
    public void AddMedicalRecord(MedicalRecord mr)
    {
        MedicalRecords.Add(mr);
    }
    public List<MedicalRecord> GetPatientHistory(int id)
    {
        return MedicalRecords
            .Where(r => r.Patient.Id == id)
            .ToList();
    }

}
