namespace Lab1.Courses;

public class OfflineCourse : Course
{
    public string Classroom { get; }

    public string Campus { get; }

    public override string ToString() => $"Очный курс {Title}, аудитория {Classroom}, кампус {Campus}.";

    public OfflineCourse(Guid id, string title, int capacity, string classroom, string campus)
        : base(id, title, capacity)
    {
        if (string.IsNullOrWhiteSpace(classroom))
        {
            throw new ArgumentException("Аудитория не может быть пустой.", nameof(classroom));
        }

        if (string.IsNullOrWhiteSpace(campus))
        {
            throw new ArgumentException("Корпус не может быть пустым.", nameof(campus));
        }

        Classroom = classroom.Trim();
        Campus = campus.Trim();
    }
}