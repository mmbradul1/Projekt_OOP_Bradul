
namespace MusicLibrary;

public class Album : MusicCollection, IPlayable
{
    private readonly List<Track> tracks = new();

    public Artist Artist { get; }

    public IReadOnlyList<Track> Tracks => tracks.AsReadOnly();

    public override string CollectionType => "Album";

    public Album(int id, string title, Artist artist)
        : base(id, title)
    {
        ArgumentNullException.ThrowIfNull(artist);

        Artist = artist;
    }

    public Track AddTrack(int id, string title,
        int durationSeconds, Genre genre)
    {
        if (tracks.Exists(t => t.Id == id))
            throw new ArgumentException("Track ID already exists.");

        Track track = new Track(
            id, title, durationSeconds, Artist, genre);

        tracks.Add(track);

        return track;
    }

    public override int GetTotalDuration()
    {
        return tracks.Sum(t => t.DurationSeconds);
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | " +
               $"Artist: {Artist.Name} | " +
               $"Tracks: {tracks.Count}";
    }

    public void Play()
    {
        foreach (Track track in tracks)
            track.Play();
    }

    public void Pause()
    {
        foreach (Track track in tracks)
            track.Pause();
    }

    public void Stop()
    {
        foreach (Track track in tracks)
            track.Stop();
    }
}
