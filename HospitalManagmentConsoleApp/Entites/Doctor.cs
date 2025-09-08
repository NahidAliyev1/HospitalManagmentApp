using HospitalManagmentConsoleApp.Entites.BaseEntity;
using HospitalManagmentConsoleApp.Enums;
using HospitalManagmentConsoleApp.Interfaces;

namespace HospitalManagmentConsoleApp.Entites;

public class Doctor : PersonBase,IPerson
{
    public byte Age { get; set; }
    public int ExperienceYear { get; set; }
    public Department Department { get; set; }

    public void DisplayInfo()
    {
        Console.WriteLine($"[Doctor] Id: {Id}, Name: {GetFullName()}, Age: {Age}, Gender: {Gender}, Experience: {ExperienceYear}, Department: {Department}");
    }

    public string GetFullName()
    {
        return $"{Name} {Surname}";
    }
}

