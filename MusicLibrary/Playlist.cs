
namespace MusicLibrary;

public class Playlist : MusicCollection, IPlayable
{
    private readonly List<Track> tracks = new();

    public IReadOnlyList<Track> Tracks => tracks.AsReadOnly();

    public override string CollectionType => "Playlist";
    public event Action<Playlist, Track>? TrackAdded;

    internal Playlist(int id, string title)
        : base(id, title)
    {
    }


    public bool AddTrack(Track track)
    {
        ArgumentNullException.ThrowIfNull(track);

        if (tracks.Exists(t => t.Id == track.Id))
            return false;

        tracks.Add(track);

        TrackAdded?.Invoke(this, track);

        return true;
    }


    public bool RemoveTrack(int id)
    {
        Track? track = tracks.Find(t => t.Id == id);

        if (track == null)
            return false;

        return tracks.Remove(track);
    }

    public override int GetTotalDuration()
    {
        return tracks.Sum(t => t.DurationSeconds);
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()} | Tracks: {tracks.Count}";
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
