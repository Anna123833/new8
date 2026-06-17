namespace new8.Model;

internal class Student
{
    private string name;
    private string surName;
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
    public string SurName
    {
        get => surName;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Surname cannot be empty!");
            }
            else
            {
                surName = value;
            }

        }
    }
    public int Age { get; set; }
    public string StudentId { get; set; }
    public string GroupId { get; set; }

    public Student()
    {
        this.Name = "Unknown";
        this.SurName = "Unknown";
    }
    public Student(
        string name,
        string surName,
        int age,
        string? studentId = null,
        string? groupId = null)
    {
        this.Name = name;
        this.SurName = surName;
        this.Age = age;
        this.StudentId = studentId;
        this.GroupId = groupId;
    }
    public void WriteIt()
    {
        Console.WriteLine(this.Name);
        Console.WriteLine(this.SurName);
        Console.WriteLine(this.Age);
        Console.WriteLine(this.StudentId);
        Console.WriteLine(this.GroupId);
        Console.WriteLine("");
    }
}
