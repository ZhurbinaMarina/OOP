namespace Lab1.People;

public class Student : User
{
    public override string ToString() => $"Студент: {FullName}";

    public Student(Guid id, string fullName) : base(id, fullName)
    {
    }
  
}