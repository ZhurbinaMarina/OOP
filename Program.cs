using Lab1.Courses;
using Lab1.People;


var courseService = new CourseService();
var teachers = new Dictionary<Guid, Teacher>();
var students = new Dictionary<Guid, Student>();

AddDemoValues();
Console.WriteLine("Добро пожаловать в систему управления курсами!");

var running = true;
while (running)
{
    PrintMenu();
    var choice = Console.ReadLine();
    try
    {
        switch (choice)
        {
            case "1":
                CreateTeacher();
                break;
            case "2":
                CreateStudent();
                break;
            case "3":
                AddCourse();
                break;
            case "4":
                RemoveCourse();
                break;
            case "5":
                AssignTeacherToCourse();
                break;
            case "6":
                EnrollStudentToCourse();
                break;
            case "7":
                ShowStudentsForCourse();
                break;
            case "8":
                ShowCoursesByTeacher();
                break;
            case "9":
                ShowAllCourses();
                break;
            case "10":
                ShowAllTeachers();
                break;
            case "11":
                ShowAllStudents();
                break;
            case "0":
                running = false;
                break;
            default:
                Console.WriteLine("Неизвестная команда. Повторите ввод.");
                break;
        }

        Console.WriteLine();
    }
    catch (Exception e)
    {
        Console.WriteLine($"Ошибка при совершении операции: {e.Message}");
    }
}

Console.WriteLine("Работа завершена.");
return;


void PrintMenu()
{
    Console.WriteLine("Меню:");
    Console.WriteLine("1. Добавить преподавателя");
    Console.WriteLine("2. Добавить студента");
    Console.WriteLine("3. Добавить курс");
    Console.WriteLine("4. Удалить курс");
    Console.WriteLine("5. Назначить преподавателя на курс");
    Console.WriteLine("6. Записать студента на курс");
    Console.WriteLine("7. Показать студентов курса");
    Console.WriteLine("8. Показать курсы преподавателя");
    Console.WriteLine("9. Показать все курсы");
    Console.WriteLine("10. Показать всех преподавателей");
    Console.WriteLine("11. Показать всех студентов");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");
}

int ReadIndex(int count)
{
    while (true)
    {
        Console.Write("Введите корректный номер: ");
        if (int.TryParse(Console.ReadLine(), out var choice) && choice > 0 && choice <= count)
            return choice - 1;
    }
}

string ReadRequired(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        var value = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(value))
        {
            return value.Trim();
        }

        Console.WriteLine("Значение не может быть пустым.");
    }
}

int ReadPositiveInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out var value) && value > 0)
        {
            return value;
        }

        Console.WriteLine("Введите положительное число.");
    }
}

void CreateTeacher()
{
    var name = ReadRequired("Введите ФИО преподавателя: ");
    var teacher = new Teacher(Guid.NewGuid(), name);
    teachers[teacher.Id] = teacher;
    Console.WriteLine($"Преподаватель добавлен: {teacher.FullName} (ID: {teacher.Id})");
}

void CreateStudent()
{
    var name = ReadRequired("Введите ФИО студента: ");
    Student student = new Student(Guid.NewGuid(), name);
    students[student.Id] = student;
    Console.WriteLine($"Студент добавлен: {student.FullName} (ID: {student.Id})");
}

void AddCourse()
{
    var title = ReadRequired("Введите название курса: ");
    var capacity = ReadPositiveInt("Введите вместимость курса: ");
    Console.Write("Введите тип курса (1 - онлайн, 2 - офлайн): ");
    var type = Console.ReadLine()?.Trim();

    Course? course = type switch
    {
        "1" => CreateOnlineCourse(title, capacity),
        "2" => CreateOfflineCourse(title, capacity),
        _ => null
    };

    if (course is null)
    {
        Console.WriteLine("Неизвестный тип курса.");
        return;
    }

    courseService.AddCourse(course);
    Console.WriteLine($"Курс добавлен: {course.Title} (ID: {course.Id})");
}

Course CreateOnlineCourse(string title, int capacity)
{
    var platform = ReadRequired("Платформа: ");
    var url = ReadRequired("Ссылка на занятие: ");
    return new OnlineCourse(Guid.NewGuid(), title, capacity, platform, url);
}

Course CreateOfflineCourse(string title, int capacity)
{
    var classroom = ReadRequired("Аудитория: ");
    var campus = ReadRequired("Кампус: ");
    return new OfflineCourse(Guid.NewGuid(), title, capacity, classroom, campus);
}

void RemoveCourse()
{
    var course = SelectCourse();
    if (course is null)
    {
        return;
    }

    Console.WriteLine(
        courseService.RemoveCourse(course.Id)
            ? $"Курс успешно удалён. (ID={course.Id})"
            : $"Ошибка при удалении курса ID={course.Id}");
}

void AssignTeacherToCourse()
{
    var teacher = SelectTeacher();
    if (teacher is null)
    {
        return;
    }

    Course? course = SelectCourse();
    if (course is null)
    {
        return;
    }


    courseService.AssignTeacher(course.Id, teacher);
    Console.WriteLine($"Преподаватель {teacher.FullName} назначен на курс {course.Title}.");
}

void EnrollStudentToCourse()
{
    var course = SelectCourse();
    if (course is null)
    {
        return;
    }

    var student = SelectStudent();
    if (student is null)
    {
        return;
    }

    courseService.EnrollStudent(course.Id, student);
    Console.WriteLine($"Студент {student.FullName} записан на курс {course.Title}.");
}

void ShowStudentsForCourse()
{
    var course = SelectCourse();
    if (course is null)
    {
        return;
    }

    if (course.Students.Count == 0)
    {
        Console.WriteLine("На курсе пока нет студентов.");
        return;
    }

    Console.WriteLine($"Студенты курса {course.Title}:");
    foreach (var student in course.Students)
    {
        Console.WriteLine($"- {student.FullName} (ID: {student.Id})");
    }
}

void ShowCoursesByTeacher()
{
    var teacher = SelectTeacher();
    if (teacher is null) return;


    var courses = courseService.GetCoursesByTeacher(teacher.Id);
    if (courses.Count == 0)

    {
        Console.WriteLine("У преподавателя нет курсов.");
        return;
    }

    Console.WriteLine($"Курсы преподавателя {teacher.FullName}:");
    foreach (var course in courses)
    {
        Console.WriteLine($"- {course}");
    }
}

void ShowAllCourses()
{
    if (courseService.Courses.Count == 0)
    {
        Console.WriteLine("Курсы отсутствуют.");
        return;
    }

    Console.WriteLine("Все курсы:");
    var courses = courseService.Courses.ToList();
    for (int i = 0; i < courses.Count; i++)
    {
        var teacherName = courses[i].Teacher?.FullName ?? "не назначен";
        Console.WriteLine($"{i + 1}. {courses[i]} | Преподаватель: {teacherName} | (ID: {courses[i].Id})");
    }
}

void ShowAllTeachers()
{
    if (teachers.Count == 0)
    {
        Console.WriteLine("Преподаватели отсутствуют.");
        return;
    }

    Console.WriteLine("Все преподаватели:");
    var teachersList = teachers.Values.ToList();
    for (int i = 0; i < teachersList.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {teachersList[i].FullName} (ID: {teachersList[i].Id})");
    }
}

void ShowAllStudents()
{
    if (students.Count == 0)
    {
        Console.WriteLine("Студенты отсутствуют.");
        return;
    }

    Console.WriteLine("Все студенты:");
    var studentsList = students.Values.ToList();
    for (int i = 0; i < studentsList.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {studentsList[i].FullName} (ID: {studentsList[i].Id})");
    }
}

Course? SelectCourse()
{
    List<Course> courses = courseService.Courses.ToList();
    if (courses.Count == 0)
    {
        Console.WriteLine("Курсы не найдены.");
        return null;
    }

    Console.WriteLine("Выберите курс:");
    ShowAllCourses();

    var index = ReadIndex(courses.Count);
    return courses[index];
}

Teacher? SelectTeacher()
{
    if (teachers.Count == 0)
    {
        Console.WriteLine("Сначала добавьте преподавателя.");
        return null;
    }

    var teacherList = teachers.Values.ToList();
    Console.WriteLine("Выберите преподавателя:");
    ShowAllTeachers();

    var index = ReadIndex(teacherList.Count);
    return teacherList[index];
}


Student? SelectStudent()
{
    if (students.Count == 0)
    {
        Console.WriteLine("Добавьте студентов.");
        return null;
    }

    var studentsList = students.Values.ToList();
    Console.WriteLine("Выберите студента:");
    ShowAllStudents();

    var index = ReadIndex(students.Count);
    return studentsList[index];
}


void AddDemoValues()
{
    Teacher teacherAnna = new Teacher(Guid.NewGuid(), "Анна Иванова");
    teachers[teacherAnna.Id] = teacherAnna;

    Teacher teacherBoris = new Teacher(Guid.NewGuid(), "Борис Смирнов");
    teachers[teacherBoris.Id] = teacherBoris;

    Course course1 = new OnlineCourse(
        Guid.NewGuid(),
        "Курс по Базам данных",
        capacity: 43,
        platform: "GoogleMeet",
        meetingUrl: "https://meet.google.com/BD");

    Course course2 = new OfflineCourse(
        Guid.NewGuid(),
        "ООП",
        capacity: 52,
        classroom: "2317а",
        campus: "Главный корпус");

    courseService.AddCourse(course1);
    courseService.AddCourse(course2);

    courseService.AssignTeacher(course1.Id, teacherAnna);
    courseService.AssignTeacher(course2.Id, teacherBoris);
}