namespace HospitalManagmentConsoleApp.Exceptions;
public class HospitalException:Exception
{
    public HospitalException():base()
    {
        throw new Exception("Default Message");
        
    }
    public HospitalException(string message):base(message) 
    {
        
    }

}
