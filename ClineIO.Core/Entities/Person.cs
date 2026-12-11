namespace ClineIO.Core.Entities;

public class Person : BaseEntity
{
    protected Person() { }

    public Person(string documentNumber, string fullname, string email, string phoneNumber, string zipCode)
    {
        DocumentNumber = documentNumber;
        FullName = fullname;
        Email = email;
        PhoneNumber = phoneNumber;
        ZipCode = zipCode;
    }

    protected Person(string documentNumber, string fullname, string email, string phoneNumber, string zipCode,
        string passwordHash, Role role) : this(documentNumber, fullname, email, phoneNumber, zipCode)
    {
        User = new User(Id, email, passwordHash, role);
    }

    public string DocumentNumber { get; private set; }
    public string FullName { get; private set; }
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }
    public string ZipCode { get; private set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Country { get; set; }

    /// <summary>Conta de acesso (tabela Users). Mesmo Id desta pessoa.</summary>
    public User? User { get; private set; }

    public void DeleteUser()
    {
        IsDeleted = true;
        User?.Delete();
    }

    public void UpdateUser(Person  person)
    {
        FullName = person.FullName;
        Email = person.Email;
        PhoneNumber = person.PhoneNumber;
        ZipCode = person.ZipCode;
        Address = person.Address;
        City = person.City;
        User?.ChangeEmail(person.Email);
    }

}
