using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MusicLibrary.Tests;

[TestClass]
public class ProjectCTests
{
    private global::MusicLibrary.MusicLibrary library = null!;
    private Track track1 = null!;
    private Track track2 = null!;
    private Playlist playlist = null!;

    [TestInitialize]
    public void Setup()
    {
        library = new global::MusicLibrary.MusicLibrary();

        Artist artist = new Artist(1, "Olivia Rodrigo");
        Album album = new Album(1, "GUTS", artist);

        track1 = album.AddTrack(1, "vampire", 219, Genre.Pop);
        track2 = album.AddTrack(2, "Test Track", 184, Genre.Rock);

        library.AddArtist(artist);
        library.AddAlbum(album);

        User user = new User(1, "Nick");
        library.AddUser(user);

        playlist = user.CreatePlaylist(1, "Favorites");
    }

    // 1. Predicate: filter by genre

    [TestMethod]
    public void FilterTracks_ByGenre_ReturnsMatchingTracks()
    {
        Predicate<Track> predicate =
            track => track.Genre == Genre.Pop;

        var result = library.FilterTracks(predicate);

        Assert.AreEqual(1, result.Count);
        Assert.AreSame(track1, result[0]);
    }

    // 2. Predicate: filter by duration

    [TestMethod]
    public void FilterTracks_ByDuration_ReturnsMatchingTracks()
    {
        var result = library.FilterTracks(
            track => track.DurationSeconds >= 200);

        Assert.AreEqual(1, result.Count);
        Assert.AreSame(track1, result[0]);
    }

    // 3. Predicate: no matching tracks

    [TestMethod]
    public void FilterTracks_NoMatches_ReturnsEmptyList()
    {
        var result = library.FilterTracks(
            track => track.Genre == Genre.Jazz);

        Assert.AreEqual(0, result.Count);
    }

    // 4. Action: play all tracks

    [TestMethod]
    public void ForEachTrack_Play_ChangesAllStates()
    {
        Action<Track> action = track => track.Play();

        library.ForEachTrack(action);

        Assert.AreEqual(PlaybackState.Playing, track1.State);
        Assert.AreEqual(PlaybackState.Playing, track2.State);
    }

    // 5. Action: stop all tracks

    [TestMethod]
    public void ForEachTrack_Stop_ChangesAllStates()
    {
        library.ForEachTrack(track => track.Play());
        library.ForEachTrack(track => track.Stop());

        Assert.AreEqual(PlaybackState.Stopped, track1.State);
        Assert.AreEqual(PlaybackState.Stopped, track2.State);
    }

    // 6. Func: total duration

    [TestMethod]
    public void CalculateTracksValue_ReturnsTotalDuration()
    {
        Func<Track, int> selector =
            track => track.DurationSeconds;

        int result = library.CalculateTracksValue(selector);

        Assert.AreEqual(403, result);
    }

    // 7. Func: empty library

    [TestMethod]
    public void CalculateTracksValue_EmptyLibrary_ReturnsZero()
    {
        var emptyLibrary =
            new global::MusicLibrary.MusicLibrary();

        int result = emptyLibrary.CalculateTracksValue(
            track => track.DurationSeconds);

        Assert.AreEqual(0, result);
    }

    // 8. Custom delegate: track titles

    [TestMethod]
    public void FormatTracks_ReturnsTrackTitles()
    {
        TrackFormatter formatter = track => track.Title;

        var result = library.FormatTracks(formatter);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual("vampire", result[0]);
        Assert.AreEqual("Test Track", result[1]);
    }

    // 9. Custom delegate: formatted duration

    [TestMethod]
    public void FormatTracks_ReturnsFormattedDuration()
    {
        TrackFormatter formatter =
            track => $"{track.Title}: {track.DurationSeconds} sec";

        var result = library.FormatTracks(formatter);

        Assert.AreEqual("vampire: 219 sec", result[0]);
        Assert.AreEqual("Test Track: 184 sec", result[1]);
    }

    // 10. Playback event

    [TestMethod]
    public void PlaybackStateChanged_Play_RaisesEvent()
    {
        int count = 0;

        track1.PlaybackStateChanged +=
            (track, oldState, newState) => count++;

        track1.Play();

        Assert.AreEqual(1, count);
    }

    // 11. Playback event arguments

    [TestMethod]
    public void PlaybackStateChanged_ReturnsCorrectArguments()
    {
        Track? receivedTrack = null;
        PlaybackState? receivedOldState = null;
        PlaybackState? receivedNewState = null;

        track1.PlaybackStateChanged +=
            (track, oldState, newState) =>
            {
                receivedTrack = track;
                receivedOldState = oldState;
                receivedNewState = newState;
            };

        track1.Play();

        Assert.AreSame(track1, receivedTrack);
        Assert.AreEqual(
            PlaybackState.Stopped, receivedOldState);

        Assert.AreEqual(
            PlaybackState.Playing, receivedNewState);
    }

    // 12. All playback state transitions

    [TestMethod]
    public void PlaybackStateChanged_PlayPauseStop_RaisesThreeEvents()
    {
        int count = 0;

        track1.PlaybackStateChanged +=
            (track, oldState, newState) => count++;

        track1.Play();
        track1.Pause();
        track1.Stop();

        Assert.AreEqual(3, count);
    }

    // 13. No event if state does not change

    [TestMethod]
    public void PlaybackStateChanged_SameState_DoesNotRaiseEvent()
    {
        int count = 0;

        track1.PlaybackStateChanged +=
            (track, oldState, newState) => count++;

        track1.Stop();

        Assert.AreEqual(0, count);
    }

    // 14. Unsubscribe from playback event

    [TestMethod]
    public void PlaybackStateChanged_Unsubscribe_DoesNotRaiseEvent()
    {
        int count = 0;

        Action<Track, PlaybackState, PlaybackState> handler =
            (track, oldState, newState) => count++;

        track1.PlaybackStateChanged += handler;

        track1.Play();

        track1.PlaybackStateChanged -= handler;

        track1.Stop();

        Assert.AreEqual(1, count);
        Assert.AreEqual(PlaybackState.Stopped, track1.State);
    }

    // 15. Playlist event

    [TestMethod]
    public void TrackAdded_AddTrack_RaisesEvent()
    {
        int count = 0;

        playlist.TrackAdded +=
            (sender, track) => count++;

        playlist.AddTrack(track1);

        Assert.AreEqual(1, count);
    }

    // 16. Playlist event arguments

    [TestMethod]
    public void TrackAdded_ReturnsCorrectArguments()
    {
        Playlist? receivedPlaylist = null;
        Track? receivedTrack = null;

        playlist.TrackAdded += (sender, track) =>
        {
            receivedPlaylist = sender;
            receivedTrack = track;
        };

        playlist.AddTrack(track1);

        Assert.AreSame(playlist, receivedPlaylist);
        Assert.AreSame(track1, receivedTrack);
    }

    // 17. Duplicate track does not raise event

    [TestMethod]
    public void TrackAdded_Duplicate_DoesNotRaiseEvent()
    {
        int count = 0;

        playlist.TrackAdded +=
            (sender, track) => count++;

        playlist.AddTrack(track1);

        bool result = playlist.AddTrack(track1);

        Assert.IsFalse(result);
        Assert.AreEqual(1, count);
    }

    // 18. Unsubscribe from playlist event

    [TestMethod]
    public void TrackAdded_Unsubscribe_DoesNotRaiseEvent()
    {
        int count = 0;

        Action<Playlist, Track> handler =
            (sender, track) => count++;

        playlist.TrackAdded += handler;

        playlist.AddTrack(track1);

        playlist.TrackAdded -= handler;

        playlist.AddTrack(track2);

        Assert.AreEqual(1, count);
        Assert.AreEqual(2, playlist.Tracks.Count);
    }
}
