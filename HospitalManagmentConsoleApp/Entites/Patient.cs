using HospitalManagmentConsoleApp.Entites.BaseEntity;
using HospitalManagmentConsoleApp.Interfaces;

namespace HospitalManagmentConsoleApp.Entites;
public class Patient:PersonBase,IPerson
{
    public byte Age { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine($"[Patient] Id: {Id}, Name: {GetFullName()}, Age: {Age}, Gender: {Gender}");
    }

    public string GetFullName()
    {
        return $"{Name}\n{Surname}"; 
    }
}

