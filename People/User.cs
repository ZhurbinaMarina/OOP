namespace Lab1.People;

public abstract class User
{
    public Guid Id { get; }

    public string FullName { get; }

    public override string ToString() => FullName;

    protected User(Guid id, string fullName)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("ID пользователя не может быть пустым.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("ФИО пользователя не может быть пустым.", nameof(fullName));
        }

        Id = id;
        FullName = fullName.Trim();
    }
}