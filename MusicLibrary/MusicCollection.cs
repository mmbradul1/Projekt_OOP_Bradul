namespace MusicLibrary;

public abstract class MusicCollection
{
    private string title = "";

    public int Id { get; }

    public string Title
    {
        get => title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Title cannot be empty.");

            title = value.Trim();
        }
    }

    public abstract string CollectionType { get; }

    protected MusicCollection(int id, string title)
    {
        if (id <= 0)
            throw new ArgumentException("Id must be positive.");

        Id = id;
        Title = title;
    }

    public abstract int GetTotalDuration();

    public virtual string GetInfo()
    {
        return $"{CollectionType}: {Title} | " +
               $"Duration: {GetTotalDuration()} sec";
    }
}
