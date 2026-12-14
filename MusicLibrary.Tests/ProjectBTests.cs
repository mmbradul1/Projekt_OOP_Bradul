
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace MusicLibrary.Tests;

[TestClass]
public class ProjectBTests
{
    private Artist artist = null!;
    private Album album = null!;
    private Playlist playlist = null!;
    private Track track1 = null!;
    private Track track2 = null!;

    [TestInitialize]
    public void Setup()
    {
        artist = new Artist(1, "Adele");
        album = new Album(1, "25", artist);

        track1 = album.AddTrack(
            1, "Hello", 295, Genre.Pop);

        track2 = album.AddTrack(
            2, "Water Under the Bridge", 240, Genre.Pop);

        User user = new User(1, "Alex");
        playlist = user.CreatePlaylist(1, "Favorites");

        playlist.AddTrack(track1);
        playlist.AddTrack(track2);
    }

    // 1. Наследование Album
    [TestMethod]
    public void Album_InheritsMusicCollection()
    {
        Assert.IsInstanceOfType(
            album, typeof(MusicCollection));
    }

    // 2. Наследование Playlist
    [TestMethod]
    public void Playlist_InheritsMusicCollection()
    {
        Assert.IsInstanceOfType(
            playlist, typeof(MusicCollection));
    }

    // 3. Абстрактное свойство
    [TestMethod]
    public void CollectionType_ReturnsCorrectType()
    {
        MusicCollection first = album;
        MusicCollection second = playlist;

        Assert.AreEqual("Album", first.CollectionType);
        Assert.AreEqual("Playlist", second.CollectionType);
    }

    // 4. Полиморфизм через абстрактный класс
    [TestMethod]
    public void GetTotalDuration_Polymorphism()
    {
        MusicCollection first = album;
        MusicCollection second = playlist;

        Assert.AreEqual(535, first.GetTotalDuration());
        Assert.AreEqual(535, second.GetTotalDuration());
    }

    // 5. Переопределение виртуального метода
    [TestMethod]
    public void GetInfo_Polymorphism()
    {
        MusicCollection first = album;
        MusicCollection second = playlist;

        StringAssert.Contains(
            first.GetInfo(), "Artist: Adele");

        StringAssert.Contains(
            second.GetInfo(), "Playlist: Favorites");

        Assert.AreNotEqual(
            first.GetInfo(), second.GetInfo());
    }

    // 6. Множественная реализация интерфейсов
    [TestMethod]
    public void Track_ImplementsTwoInterfaces()
    {
        Assert.IsInstanceOfType(
            track1, typeof(IPlayable));

        Assert.IsInstanceOfType(
            track1, typeof(IComparable<Track>));
    }

    // 7. Полиморфизм через интерфейс: Track
    [TestMethod]
    public void Play_TrackThroughInterface()
    {
        IPlayable playable = track1;

        playable.Play();

        Assert.AreEqual(
            PlaybackState.Playing, track1.State);

        Assert.AreEqual(
            PlaybackState.Stopped, track2.State);
    }

    // 8. Полиморфизм через интерфейс: Album
    [TestMethod]
    public void Play_AlbumThroughInterface()
    {
        IPlayable playable = album;

        playable.Play();

        Assert.AreEqual(
            PlaybackState.Playing, track1.State);

        Assert.AreEqual(
            PlaybackState.Playing, track2.State);
    }

    // 9. Полиморфизм через интерфейс: Playlist
    [TestMethod]
    public void Play_PlaylistThroughInterface()
    {
        IPlayable playable = playlist;

        playable.Play();

        Assert.AreEqual(
            PlaybackState.Playing, track1.State);

        Assert.AreEqual(
            PlaybackState.Playing, track2.State);
    }

    // 10. Пауза воспроизведения
    [TestMethod]
    public void Pause_Album_AllTracksPaused()
    {
        IPlayable playable = album;

        playable.Play();
        playable.Pause();

        Assert.AreEqual(
            PlaybackState.Paused, track1.State);

        Assert.AreEqual(
            PlaybackState.Paused, track2.State);
    }

    // 11. Остановка воспроизведения
    [TestMethod]
    public void Stop_Playlist_AllTracksStopped()
    {
        IPlayable playable = playlist;

        playable.Play();
        playable.Stop();

        Assert.AreEqual(
            PlaybackState.Stopped, track1.State);

        Assert.AreEqual(
            PlaybackState.Stopped, track2.State);
    }

    // 12. Сравнение композиций
    [TestMethod]
    public void CompareTo_DifferentDuration()
    {
        Assert.IsTrue(track1.CompareTo(track2) > 0);
        Assert.IsTrue(track2.CompareTo(track1) < 0);
    }

    // 13. Сравнение одинаковой продолжительности
    [TestMethod]
    public void CompareTo_EqualDuration_ReturnsZero()
    {
        track2.DurationSeconds = 295;

        Assert.AreEqual(0, track1.CompareTo(track2));
    }

    // 14. Сравнение с null
    [TestMethod]
    public void CompareTo_Null_ReturnsPositive()
    {
        Assert.IsTrue(track1.CompareTo(null) > 0);
    }

    // 15. Сортировка композиций
    [TestMethod]
    public void SortTracks_ReturnsAscendingOrder()
    {
        var library =
            new global::MusicLibrary.MusicLibrary();

        library.AddArtist(artist);
        library.AddAlbum(album);

        var sorted = library.GetTracksSortedByDuration();

        Assert.AreEqual(2, sorted.Count);
        Assert.AreSame(track2, sorted[0]);
        Assert.AreSame(track1, sorted[1]);
    }

    // 16. Проверка некорректного ID
    [TestMethod]
    [DataRow(0)]
    [DataRow(-1)]
    public void Album_InvalidId_ThrowsException(int id)
    {
        Assert.ThrowsException<ArgumentException>(
            () => new Album(id, "Test", artist));
    }

    // 17. Проверка некорректного названия
    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Album_InvalidTitle_ThrowsException(string title)
    {
        Assert.ThrowsException<ArgumentException>(
            () => new Album(2, title, artist));
    }

    // 18. Проверка некорректной продолжительности
    [TestMethod]
    [DataRow(0)]
    [DataRow(-100)]
    public void Track_InvalidDuration_ThrowsException(
        int duration)
    {
        Assert.ThrowsException<ArgumentException>(
            () => album.AddTrack(
                3, "Test", duration, Genre.Pop));
    }
}
