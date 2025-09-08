namespace HospitalManagmentConsoleApp.Entites;

public class Appointment
{
    public Patient Patient{ get; set; }
    public int PatientId { get; set; }

    public DateTime AppointmentDate { get; set; }=DateTime.Now;
    public Doctor Doctor { get; set; }
    public int DoctorId { get; set; }
}

