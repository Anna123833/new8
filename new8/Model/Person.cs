namespace new8.Model;

internal enum Role
{
    User,
    Developer,
    maanger,
    Admin,
}
internal class Person
{
    private string name;
    public string Name 
    { 
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Name cannot be empty!");
            }
            else
            {
                name = value;
            }
            
        }   
    }
    public Role PersonRole { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public Person()
    {
        //this.Name = string.Empty;
        this.Name = "Unknown";
        this.Email = "unknown";
    }
    public Person(
        string name, 
        DateOnly age, 
        string email, 
        string? phoneNumber = null,
        Role role = Role.User)
    {
        this.Name = name;
        this.BirthDate = age;
        this.Email = email;
        this.PhoneNumber = phoneNumber;
        this.PersonRole = role;
    }
    public void Print()
    {
        Console.WriteLine(this.Name);
        Console.WriteLine(this.BirthDate);
        Console.WriteLine(this.Email);
        Console.WriteLine(this.PhoneNumber);
        Console.WriteLine(this.PersonRole);
        Console.WriteLine("");
    }
}
