
namespace MusicLibrary;

public class Artist
{
    private string name = "";

    public int Id { get; }

    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty.");

            name = value.Trim();
        }
    }

    public Artist(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("Id must be positive.");

        Id = id;
        Name = name;
    }
}
