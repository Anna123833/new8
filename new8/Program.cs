using new8.Model;
Person person = new Person(
    "Anna",
    new DateOnly(2001, 01, 01),
    "Anna@gmail.com",
    "+995888773311",
    Role.Admin);
Person person1 = new Person();
person1.Name = "Anna";
person1.BirthDate = new DateOnly(2001, 01, 01);
person1.Email = "Anna123414@gmail.com";
person1.PhoneNumber = "+999888777111";
person1.PersonRole = Role.User;
person.Print();
person1.Print();
Student student1 = new Student();
student1.Name = "Anna";
student1.SurName = "Agumava";
student1.Age = 15;
student1.StudentId = "anna888777111";
student1.GroupId = "o53kahoot";
student1.WriteIt();