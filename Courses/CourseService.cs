using Lab1.People;

namespace Lab1.Courses;

public class CourseService
{
    private readonly Dictionary<Guid, Course> _courses = new();

    public IReadOnlyCollection<Course> Courses => _courses.Values.ToList();

    public void AddCourse(Course course)
    {   
        if(_courses.ContainsKey(course.Id)) throw new ArgumentException("Курс с данным ID уже добавлен.", nameof(course));
        _courses.Add(course.Id, course);
    }

    public bool RemoveCourse(Guid courseId) => _courses.Remove(courseId);

    public Course GetCourse(Guid courseId)
    {
        if (!_courses.TryGetValue(courseId, out var course))
        {
            throw new KeyNotFoundException("Курс не найден");
        }

        return course;
    }

    public void AssignTeacher(Guid courseId, Teacher teacher)
    {
        var course = GetCourse(courseId);
        course.AssignTeacher(teacher);
    }

    public void EnrollStudent(Guid courseId, Student student)
    {
        var course = GetCourse(courseId);
        course.EnrollStudent(student);
    }
    
    public IReadOnlyCollection<Course> GetCoursesByTeacher(Guid teacherId)
    {
        return _courses.Values.Where(course => course.Teacher?.Id == teacherId).ToList();
    }
}

