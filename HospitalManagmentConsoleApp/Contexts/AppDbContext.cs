using HospitalManagmentConsoleApp.Entites;

namespace HospitalManagmentConsoleApp.Contexts;
public class AppDbContext
{

    public Patient[] Patients = new Patient[0]; 
    public Doctor[] Doctors =new Doctor[0];
    public Appointment[] Appointments = new Appointment[0];


   
    public void AddNewPatient(Patient patient)
    {
        Array.Resize(ref Patients, Patients.Length + 1);
        Patients[Patients.Length - 1] = patient;

        HospitalStats.TotalPatientCount++;
    }

    public void AddNewDoctor(Doctor doctor)
    {
        Array.Resize(ref Doctors, Doctors.Length + 1);
        Doctors[Doctors.Length - 1] = doctor;
        HospitalStats.TotalDoctorCount++;
    }

    public void AddNewAppointment(Appointment appointment)
    {
        Array.Resize(ref Appointments, Appointments.Length + 1);
        Appointments[Appointments.Length - 1] = appointment;
        HospitalStats.TotalAppointmentCount++;
    }
    public Patient[] GetAllPatient()
    {
        return Patients;
    }

    public Doctor[] GetAllDoctor()
    {
        return Doctors;
    }

    public Appointment[] GetAllAppointment()
    {
        return Appointments;
    }

}
