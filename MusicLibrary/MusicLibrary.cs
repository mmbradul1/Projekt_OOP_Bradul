
namespace MusicLibrary;

public class MusicLibrary
{
    private readonly List<Artist> artists = new();
    private readonly List<Album> albums = new();
    private readonly List<User> users = new();

    public IReadOnlyList<Artist> Artists =>
        artists.AsReadOnly();

    public IReadOnlyList<Album> Albums =>
        albums.AsReadOnly();

    public IReadOnlyList<User> Users =>
        users.AsReadOnly();

    public MusicLibrary()
    {
    }

    public bool AddArtist(Artist artist)
    {
        ArgumentNullException.ThrowIfNull(artist);

        if (artists.Exists(a => a.Id == artist.Id))
            return false;

        artists.Add(artist);

        return true;
    }

    public bool AddAlbum(Album album)
    {
        ArgumentNullException.ThrowIfNull(album);

        if (albums.Exists(a => a.Id == album.Id))
            return false;

        if (!artists.Contains(album.Artist))
            return false;

        albums.Add(album);

        return true;
    }

    public bool AddUser(User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        if (users.Exists(u => u.Id == user.Id))
            return false;

        users.Add(user);

        return true;
    }

    public List<Track> GetAllTracks()
    {
        return albums.SelectMany(a => a.Tracks).ToList();
    }

    public List<Track> FindTracks(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return new List<Track>();

        query = query.Trim();

        return GetAllTracks().FindAll(t =>
            t.Title.Contains(query,
                StringComparison.OrdinalIgnoreCase));
    }

    public List<Track> GetTracksSortedByDuration()
    {
        List<Track> tracks = GetAllTracks();

        tracks.Sort();

        return tracks;
    }
}
