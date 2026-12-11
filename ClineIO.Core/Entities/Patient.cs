namespace ClineIO.Core.Entities;

public class Patient : Person
{
    protected Patient(){}
    
    public Patient(string documentNumber, string fullname, string email, string phoneNumber, string zipCode, string passwordHash, Role role) : base(documentNumber, fullname, email, phoneNumber, zipCode, passwordHash, role)
    {
        AppointmentsAsPatient = new List<Appointment?>();
    }

    public List<Appointment?> AppointmentsAsPatient { get; private set; }
    public List<Appointment?> GetAppointmentHistory()
    {
        return AppointmentsAsPatient;
    }
}