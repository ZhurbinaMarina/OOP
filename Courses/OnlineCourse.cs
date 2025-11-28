namespace Lab1.Courses;

public class OnlineCourse : Course
{
    
    public string Platform { get; }

    public string MeetingUrl { get; }
    
    public override string ToString() =>
        $"Онлайн курс {Title} на платформе {Platform}. Ссылка: {MeetingUrl}.";
    
    
    public OnlineCourse(Guid id, string title, int capacity, string platform, string meetingUrl)
        : base(id, title, capacity)
    {
        if (string.IsNullOrWhiteSpace(platform))
        {
            throw new ArgumentException("Платформа не может быть пустой.", nameof(platform));
        }

        if (string.IsNullOrWhiteSpace(meetingUrl))
        {
            throw new ArgumentException("Ссылка не может быть пустой.", nameof(meetingUrl));
        }

        Platform = platform.Trim();
        MeetingUrl = meetingUrl.Trim();
    }


}

