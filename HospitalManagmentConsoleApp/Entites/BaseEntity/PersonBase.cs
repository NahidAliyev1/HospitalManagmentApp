using HospitalManagmentConsoleApp.Enums;

namespace HospitalManagmentConsoleApp.Entites.BaseEntity;
public abstract class PersonBase
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public Gender Gender { get; set; }
}
