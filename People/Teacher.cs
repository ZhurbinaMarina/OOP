namespace Lab1.People;

public class Teacher : User
{
    public override string ToString() => $"Преподаватель: {FullName}";
    
    public Teacher(Guid id, string fullName) : base(id, fullName)
    {

    }
}