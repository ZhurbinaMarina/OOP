using Lab1.People;

namespace Lab1.Courses;

public abstract class Course
{
    private readonly List<Student> _students = new();
    public Guid Id { get; }

    public string Title { get; }

    public Teacher? Teacher { get; private set; }

    public int Capacity { get; }
    public IReadOnlyList<Student> Students => _students;

    protected Course(Guid id, string title, int capacity)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("Id курса не может быть пустым.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Имя курса не может быть пустым.", nameof(title));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Вместимость должна быть больше 0");
        }

        Id = id;
        Title = title.Trim();
        Capacity = capacity;
    }

    
    public void AssignTeacher(Teacher teacher)
    {
        Teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
    }

    public void EnrollStudent(Student student)
    {
        if (student is null)
        {
            throw new ArgumentNullException(nameof(student));
        }

        if (_students.Any(s => s.Id == student.Id))
        {
            throw new InvalidOperationException("Данный студент уже добавлен.");
        }

        if (_students.Count >= Capacity)
        {
            throw new InvalidOperationException("Данный курс заполнен");
        }
        
        _students.Add(student);
    }
}