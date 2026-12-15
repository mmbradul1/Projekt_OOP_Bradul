
namespace MusicLibrary;

public class Track : IPlayable, IComparable<Track>
{

    private string title = "";
    private int durationSeconds;
    private Genre genre;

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

    public int DurationSeconds
    {
        get => durationSeconds;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Duration must be positive.");

            durationSeconds = value;
        }
    }

    public Artist Artist { get; }

    public Genre Genre
    {
        get => genre;
        set
        {
            if (!Enum.IsDefined(value))
                throw new ArgumentException("Invalid genre.");

            genre = value;
        }
    }

    public PlaybackState State { get; private set; }

    public event Action<Track, PlaybackState, PlaybackState>?
        PlaybackStateChanged;

    internal Track(int id, string title,
        int durationSeconds, Artist artist, Genre genre)
    {
        if (id <= 0)
            throw new ArgumentException("Id must be positive.");

        ArgumentNullException.ThrowIfNull(artist);

        Id = id;
        Title = title;
        DurationSeconds = durationSeconds;
        Artist = artist;
        Genre = genre;
        State = PlaybackState.Stopped;
    }

    private void ChangeState(PlaybackState newState)
    {
        if (State == newState)
            return;

        PlaybackState oldState = State;

        State = newState;

        PlaybackStateChanged?.Invoke(this, oldState, newState);
    }


    public void Play()
    {
        ChangeState(PlaybackState.Playing);
    }

    public void Pause()
    {
        if (State == PlaybackState.Playing)
        {
            ChangeState(PlaybackState.Paused);
        }
    }

    public void Stop()
    {
        ChangeState(PlaybackState.Stopped);
    }


    public int CompareTo(Track? other)
    {
        if (other == null)
            return 1;

        return DurationSeconds.CompareTo(
            other.DurationSeconds);
    }


}
