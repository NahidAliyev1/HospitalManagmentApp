using HospitalManagmentConsoleApp.Contexts;
using HospitalManagmentConsoleApp.Entites;
using HospitalManagmentConsoleApp.Enums;

namespace HospitalManagmentConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {



            AppDbContext context = new AppDbContext();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n=== HOSPITAL MANAGEMENT MENU ===");
                Console.WriteLine("1. Yeni xəstə əlavə et");
                Console.WriteLine("2. Yeni həkim əlavə et");
                Console.WriteLine("3. Həkimə xəstə təyin et (Appointment)");
                Console.WriteLine("4. Xəstələrin siyahısı");
                Console.WriteLine("5. Həkimlərin siyahısı");
                Console.WriteLine("6. Statistikaya bax");
                Console.WriteLine("7. Çıxış");
                Console.Write("Seçim: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": // Yeni xəstə
                        try
                        {
                            Console.Write("Xəstə adı: ");
                            string name = Console.ReadLine();

                            Console.Write("Xəstə soyadı: ");
                            string surname = Console.ReadLine();

                            Console.Write("Yaş: ");
                            byte age = byte.Parse(Console.ReadLine());

                            Console.Write("Gender (0-Male, 1-Female, 2-AttackHelicopter): ");
                            Gender gender = (Gender)int.Parse(Console.ReadLine());

                            var patient = new Patient
                            {
                                Id = HospitalStats.TotalPatientCount + 1,
                                Name = name,
                                Surname = surname,
                                Age = age,
                                Gender = gender
                            };
                            context.AddNewPatient(patient);
                            Console.WriteLine("✅ Yeni xəstə əlavə olundu.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Xəstə əlavə edilə bilmədi: {ex.Message}");
                        }
                        break;

                    case "2": // Yeni həkim
                        try
                        {
                            Console.Write("Həkim adı: ");
                            string name = Console.ReadLine();

                            Console.Write("Həkim soyadı: ");
                            string surname = Console.ReadLine();

                            Console.Write("Yaş: ");
                            byte age = byte.Parse(Console.ReadLine());

                            Console.Write("Təcrübə ili: ");
                            int exp = int.Parse(Console.ReadLine());

                            Console.Write("Gender (0-Male, 1-Female, 2-AttackHelicopter): ");
                            Gender gender = (Gender)int.Parse(Console.ReadLine());

                            Console.Write("Department (0-Terapiya, 1-Cerrahiyye, 2-Pediatriya, 3-Kardiologiya): ");
                            Department dept = (Department)int.Parse(Console.ReadLine());

                            var doctor = new Doctor
                            {
                                Id = HospitalStats.TotalDoctorCount + 1,
                                Name = name,
                                Surname = surname,
                                Age = age,
                                ExperienceYear = exp,
                                Gender = gender,
                                Department = dept
                            };
                            context.AddNewDoctor(doctor);
                            Console.WriteLine("✅ Yeni həkim əlavə olundu.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Həkim əlavə edilə bilmədi: {ex.Message}");
                        }
                        break;

                    case "3": // Appointment
                        try
                        {
                            Console.Write("Xəstə Id: ");
                            int patientId = int.Parse(Console.ReadLine());

                            Console.Write("Həkim Id: ");
                            int doctorId = int.Parse(Console.ReadLine());

                            var appointment = new Appointment
                            {
                                PatientId = patientId,
                                DoctorId = doctorId
                            };
                            context.AddNewAppointment(appointment);
                            Console.WriteLine("✅ Xəstə həkimə təyin olundu.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠️ Appointment əlavə edilə bilmədi: {ex.Message}");
                        }
                        break;

                    case "4": // Bütün xəstələr
                        var patients = context.GetAllPatient();
                        if (patients.Length == 0) Console.WriteLine("⚠️ Xəstə yoxdur.");
                        foreach (var p in patients) p.DisplayInfo();
                        break;

                    case "5": // Bütün həkimlər
                        var doctors = context.GetAllDoctor();
                        if (doctors.Length == 0) Console.WriteLine("⚠️ Həkim yoxdur.");
                        foreach (var d in doctors) d.DisplayInfo();
                        break;

                    case "6": // Statistikaya bax
                        Console.WriteLine($"👥 Total Patients: {HospitalStats.TotalPatientCount}");
                        Console.WriteLine($"👨‍⚕️ Total Doctors: {HospitalStats.TotalDoctorCount}");
                        Console.WriteLine($"📅 Total Appointments: {HospitalStats.TotalAppointmentCount}");
                        break;

                    case "7": // Çıxış
                        running = false;
                        Console.WriteLine("👋 Proqramdan çıxıldı.");
                        break;

                    default:
                        Console.WriteLine("⚠️ Yanlış seçim!");
                        break;
                }
            }
        }
    }
}
