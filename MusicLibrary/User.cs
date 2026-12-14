
namespace MusicLibrary;

public class User
{
    private string name = "";
    private readonly List<Playlist> playlists = new();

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

    public IReadOnlyList<Playlist> Playlists =>
        playlists.AsReadOnly();

    public User(int id, string name)
    {
        if (id <= 0)
            throw new ArgumentException("Id must be positive.");

        Id = id;
        Name = name;
    }

    public Playlist CreatePlaylist(int id, string title)
    {
        if (playlists.Exists(p => p.Id == id))
            throw new ArgumentException("Playlist ID already exists.");

        Playlist playlist = new Playlist(id, title);

        playlists.Add(playlist);

        return playlist;
    }

    public bool RemovePlaylist(int id)
    {
        Playlist? playlist = playlists.Find(p => p.Id == id);

        if (playlist == null)
            return false;

        return playlists.Remove(playlist);
    }
}
