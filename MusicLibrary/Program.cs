
namespace MusicLibrary;

internal class Program
{
    private static readonly MusicLibrary library = new();

    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("Music Library Management System");
            Console.WriteLine("1. Manage artists");
            Console.WriteLine("2. Manage albums");
            Console.WriteLine("3. Manage tracks");
            Console.WriteLine("4. Manage users");
            Console.WriteLine("5. Manage playlists");
            Console.WriteLine("6. Search tracks");
            Console.WriteLine("7. Playback management");
            Console.WriteLine("8. Sort tracks by duration");
            Console.WriteLine("9. Demonstrate polymorphism");
            Console.WriteLine("10. Filter tracks");
            Console.WriteLine("11. Demonstrate delegates");
            Console.WriteLine("12. Demonstrate events");
            Console.WriteLine("0. Exit");

            Console.Write("Choose an option: ");
            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        ManageArtists();
                        break;

                    case "2":
                        ManageAlbums();
                        break;

                    case "3":
                        ManageTracks();
                        break;

                    case "4":
                        ManageUsers();
                        break;

                    case "5":
                        ManagePlaylists();
                        break;

                    case "6":
                        SearchTracks();
                        break;

                    case "7":
                        ManagePlayback();
                        break;

                    case "8":
                        SortTracks();
                        break;

                    case "9":
                        DemonstratePolymorphism();
                        break;

                    case "10":
                        FilterTracks();
                        break;

                    case "11":
                        DemonstrateDelegates();
                        break;

                    case "12":
                        DemonstrateEvents();
                        break;

                    case "0":
                    case null:
                        return;

                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static int ReadPositiveInt(string message)
    {
        Console.Write(message);

        if (!int.TryParse(Console.ReadLine(), out int value)
            || value <= 0)
        {
            throw new ArgumentException(
                "Enter a positive integer.");
        }

        return value;
    }

    private static string ReadText(string message)
    {
        Console.Write(message);

        string? value = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                "Value cannot be empty.");
        }

        return value.Trim();
    }


    private static void ManageArtists()
    {
        Console.WriteLine();
        Console.WriteLine("Artist management");
        Console.WriteLine("1. Add artist");
        Console.WriteLine("2. View all artists");
        Console.WriteLine("0. Back");

        Console.Write("Choose an option: ");

        switch (Console.ReadLine())
        {
            case "1":
                {
                    int id = ReadPositiveInt("Artist ID: ");
                    string name = ReadText("Artist name: ");

                    Artist artist = new Artist(id, name);

                    if (library.AddArtist(artist))
                        Console.WriteLine("Artist added successfully.");
                    else
                        Console.WriteLine("Artist ID already exists.");

                    break;
                }

            case "2":
                {
                    if (library.Artists.Count == 0)
                    {
                        Console.WriteLine("No artists found.");
                        break;
                    }

                    foreach (Artist artist in library.Artists)
                    {
                        Console.WriteLine(
                            $"ID: {artist.Id} | Name: {artist.Name}");
                    }

                    break;
                }

            case "0":
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }


    private static void ManageAlbums()
    {
        Console.WriteLine();
        Console.WriteLine("Album management");
        Console.WriteLine("1. Add album");
        Console.WriteLine("2. View all albums");
        Console.WriteLine("0. Back");

        Console.Write("Choose an option: ");

        switch (Console.ReadLine())
        {
            case "1":
                {
                    if (library.Artists.Count == 0)
                    {
                        Console.WriteLine("Add an artist first.");
                        break;
                    }

                    foreach (Artist item in library.Artists)
                    {
                        Console.WriteLine(
                            $"ID: {item.Id} | Name: {item.Name}");
                    }

                    int artistId = ReadPositiveInt("Artist ID: ");

                    Artist? artist = library.Artists
                        .FirstOrDefault(a => a.Id == artistId);

                    if (artist == null)
                    {
                        Console.WriteLine("Artist not found.");
                        break;
                    }

                    int id = ReadPositiveInt("Album ID: ");
                    string title = ReadText("Album title: ");

                    Album album = new Album(id, title, artist);

                    if (library.AddAlbum(album))
                        Console.WriteLine("Album added successfully.");
                    else
                        Console.WriteLine("Unable to add album.");

                    break;
                }

            case "2":
                {
                    if (library.Albums.Count == 0)
                    {
                        Console.WriteLine("No albums found.");
                        break;
                    }

                    foreach (Album album in library.Albums)
                    {
                        Console.WriteLine(
                            $"ID: {album.Id} | {album.GetInfo()}");
                    }

                    break;
                }

            case "0":
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }

    private static void ManageTracks()
    {
        Console.WriteLine();
        Console.WriteLine("Track management");
        Console.WriteLine("1. Add track to album");
        Console.WriteLine("2. View all tracks");
        Console.WriteLine("0. Back");

        Console.Write("Choose an option: ");

        switch (Console.ReadLine())
        {
            case "1":
                {
                    if (library.Albums.Count == 0)
                    {
                        Console.WriteLine("Add an album first.");
                        break;
                    }

                    foreach (Album item in library.Albums)
                    {
                        Console.WriteLine(
                            $"ID: {item.Id} | {item.Title}");
                    }

                    int albumId = ReadPositiveInt("Album ID: ");

                    Album? album = library.Albums
                        .FirstOrDefault(a => a.Id == albumId);

                    if (album == null)
                    {
                        Console.WriteLine("Album not found.");
                        break;
                    }

                    int id = ReadPositiveInt("Track ID: ");

                    if (library.GetAllTracks().Exists(t => t.Id == id))
                    {
                        Console.WriteLine("Track ID already exists.");
                        break;
                    }

                    string title = ReadText("Track title: ");

                    int duration = ReadPositiveInt(
                        "Duration in seconds: ");

                    Console.WriteLine("Available genres:");

                    foreach (Genre item in Enum.GetValues<Genre>())
                    {
                        Console.WriteLine($"{(int)item}. {item}");
                    }

                    Console.Write("Choose genre: ");

                    if (!int.TryParse(Console.ReadLine(), out int genreId)
                        || !Enum.IsDefined(typeof(Genre), genreId))
                    {
                        Console.WriteLine("Invalid genre.");
                        break;
                    }

                    Track track = album.AddTrack(
    id, title, duration, (Genre)genreId);

                    track.PlaybackStateChanged += OnPlaybackStateChanged;

                    Console.WriteLine("Track added successfully.");
                    break;
                }

            case "2":
                {
                    ShowTracks(library.GetAllTracks());
                    break;
                }

            case "0":
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }


    private static void ShowTracks(IEnumerable<Track> tracks)
    {
        if (!tracks.Any())
        {
            Console.WriteLine("No tracks found.");
            return;
        }

        foreach (Track track in tracks)
        {
            Console.WriteLine();
            Console.WriteLine($"Track ID : {track.Id}");
            Console.WriteLine($"Title    : {track.Title}");
            Console.WriteLine($"Artist   : {track.Artist.Name}");
            Console.WriteLine($"Duration : {track.DurationSeconds} sec");
            Console.WriteLine($"Genre    : {track.Genre}");
            Console.WriteLine($"State    : {track.State}");
        }

        Console.WriteLine();
    }



    private static void ManageUsers()
    {
        Console.WriteLine();
        Console.WriteLine("User management");
        Console.WriteLine("1. Add user");
        Console.WriteLine("2. View all users");
        Console.WriteLine("0. Back");

        Console.Write("Choose an option: ");

        switch (Console.ReadLine())
        {
            case "1":
                {
                    int id = ReadPositiveInt("User ID: ");
                    string name = ReadText("User name: ");

                    User user = new User(id, name);

                    if (library.AddUser(user))
                        Console.WriteLine("User added successfully.");
                    else
                        Console.WriteLine("User ID already exists.");

                    break;
                }

            case "2":
                {
                    if (library.Users.Count == 0)
                    {
                        Console.WriteLine("No users found.");
                        break;
                    }

                    foreach (User user in library.Users)
                    {
                        Console.WriteLine(
                            $"ID: {user.Id} | " +
                            $"Name: {user.Name} | " +
                            $"Playlists: {user.Playlists.Count}");
                    }

                    break;
                }

            case "0":
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }


    private static void ManagePlaylists()
    {
        if (library.Users.Count == 0)
        {
            Console.WriteLine("Add a user first.");
            return;
        }

        Console.WriteLine("Available users:");

        foreach (User item in library.Users)
        {
            Console.WriteLine($"ID: {item.Id} | Name: {item.Name}");
        }

        int userId = ReadPositiveInt("User ID: ");

        User? user = library.Users
            .FirstOrDefault(u => u.Id == userId);

        if (user == null)
        {
            Console.WriteLine("User not found.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"Playlist management: {user.Name}");
        Console.WriteLine("1. Create playlist");
        Console.WriteLine("2. View all playlists");
        Console.WriteLine("3. Add track to playlist");
        Console.WriteLine("4. Remove track from playlist");
        Console.WriteLine("5. View playlist tracks");
        Console.WriteLine("6. Delete playlist");
        Console.WriteLine("0. Back");

        Console.Write("Choose an option: ");

        switch (Console.ReadLine())
        {
            case "1":
                {
                    int id = ReadPositiveInt("Playlist ID: ");
                    string title = ReadText("Playlist title: ");

                    Playlist playlist = user.CreatePlaylist(id, title);

                    playlist.TrackAdded += OnTrackAdded;

                    Console.WriteLine("Playlist created successfully.");
                    break;
                }

            case "2":
                {
                    if (user.Playlists.Count == 0)
                    {
                        Console.WriteLine("No playlists found.");
                        break;
                    }

                    foreach (Playlist playlist in user.Playlists)
                    {
                        Console.WriteLine(
                            $"ID: {playlist.Id} | {playlist.GetInfo()}");
                    }

                    break;
                }

            case "3":
                {
                    Playlist? playlist = SelectPlaylist(user);

                    if (playlist == null)
                        break;

                    List<Track> tracks = library.GetAllTracks();

                    if (tracks.Count == 0)
                    {
                        Console.WriteLine("No tracks available.");
                        break;
                    }

                    ShowTracks(tracks);

                    int trackId = ReadPositiveInt("Track ID: ");

                    Track? track = tracks.Find(t => t.Id == trackId);

                    if (track == null)
                    {
                        Console.WriteLine("Track not found.");
                        break;
                    }

                    if (playlist.AddTrack(track))
                        Console.WriteLine("Track added to playlist.");
                    else
                        Console.WriteLine("Track already exists in playlist.");

                    break;
                }

            case "4":
                {
                    Playlist? playlist = SelectPlaylist(user);

                    if (playlist == null)
                        break;

                    ShowTracks(playlist.Tracks);

                    int trackId = ReadPositiveInt("Track ID: ");

                    if (playlist.RemoveTrack(trackId))
                        Console.WriteLine("Track removed from playlist.");
                    else
                        Console.WriteLine("Track not found.");

                    break;
                }

            case "5":
                {
                    Playlist? playlist = SelectPlaylist(user);

                    if (playlist == null)
                        break;

                    Console.WriteLine(playlist.GetInfo());

                    ShowTracks(playlist.Tracks);
                    break;
                }

            case "6":
                {
                    Playlist? playlist = SelectPlaylist(user);

                    if (playlist == null)
                        break;

                    Console.Write("Delete playlist? (y/n): ");

                    if (Console.ReadLine()?.Trim().ToLower() == "y")
                    {
                        if (user.RemovePlaylist(playlist.Id))
                            Console.WriteLine("Playlist deleted successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Deletion cancelled.");
                    }

                    break;
                }

            case "0":
                break;

            default:
                Console.WriteLine("Invalid option.");
                break;
        }
    }


    private static Playlist? SelectPlaylist(User user)
    {
        if (user.Playlists.Count == 0)
        {
            Console.WriteLine("No playlists found.");
            return null;
        }

        foreach (Playlist item in user.Playlists)
        {
            Console.WriteLine(
                $"ID: {item.Id} | {item.Title}");
        }

        int id = ReadPositiveInt("Playlist ID: ");

        Playlist? playlist = user.Playlists
            .FirstOrDefault(p => p.Id == id);

        if (playlist == null)
            Console.WriteLine("Playlist not found.");

        return playlist;
    }


    private static void SearchTracks()
    {
        Console.WriteLine();
        Console.WriteLine("Track search");

        string query = ReadText("Enter track title: ");

        List<Track> results = library.FindTracks(query);

        Console.WriteLine($"Found tracks: {results.Count}");

        ShowTracks(results);
    }


    private static void ManagePlayback()
    {
        Console.WriteLine();
        Console.WriteLine("Playback management");
        Console.WriteLine("1. Track");
        Console.WriteLine("2. Album");
        Console.WriteLine("3. Playlist");
        Console.WriteLine("0. Back");

        Console.Write("Select object type: ");

        IPlayable playable;
        IEnumerable<Track> tracks;

        switch (Console.ReadLine())
        {
            case "1":
                {
                    if (library.GetAllTracks().Count == 0)
                    {
                        Console.WriteLine("No tracks found.");
                        return;
                    }

                    ShowTracks(library.GetAllTracks());

                    int id = ReadPositiveInt("Track ID: ");

                    Track? track = library.GetAllTracks()
                        .FirstOrDefault(t => t.Id == id);

                    if (track == null)
                    {
                        Console.WriteLine("Track not found.");
                        return;
                    }

                    playable = track;
                    tracks = new[] { track };
                    break;
                }

            case "2":
                {
                    if (library.Albums.Count == 0)
                    {
                        Console.WriteLine("No albums found.");
                        return;
                    }

                    foreach (Album item in library.Albums)
                    {
                        Console.WriteLine(
                            $"ID: {item.Id} | {item.Title}");
                    }

                    int id = ReadPositiveInt("Album ID: ");

                    Album? album = library.Albums
                        .FirstOrDefault(a => a.Id == id);

                    if (album == null)
                    {
                        Console.WriteLine("Album not found.");
                        return;
                    }

                    playable = album;
                    tracks = album.Tracks;
                    break;
                }

            case "3":
                {
                    if (library.Users.Count == 0)
                    {
                        Console.WriteLine("No users found.");
                        return;
                    }

                    foreach (User item in library.Users)
                    {
                        Console.WriteLine(
                            $"ID: {item.Id} | {item.Name}");
                    }

                    int id = ReadPositiveInt("User ID: ");

                    User? user = library.Users
                        .FirstOrDefault(u => u.Id == id);

                    if (user == null)
                    {
                        Console.WriteLine("User not found.");
                        return;
                    }

                    Playlist? playlist = SelectPlaylist(user);

                    if (playlist == null)
                        return;

                    playable = playlist;
                    tracks = playlist.Tracks;
                    break;
                }

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                return;
        }

        if (!tracks.Any())
        {
            Console.WriteLine("No tracks to play.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("1. Play");
        Console.WriteLine("2. Pause");
        Console.WriteLine("3. Stop");
        Console.WriteLine("0. Back");

        Console.Write("Choose an action: ");

        switch (Console.ReadLine())
        {
            case "1":
                playable.Play();
                break;

            case "2":
                playable.Pause();
                break;

            case "3":
                playable.Stop();
                break;

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                return;
        }

        Console.WriteLine("Current playback state:");

        ShowTracks(tracks);
    }

    private static void SortTracks()
    {
        Console.WriteLine();
        Console.WriteLine("Tracks sorted by duration:");

        List<Track> sortedTracks =
            library.GetTracksSortedByDuration();

        ShowTracks(sortedTracks);
    }

    private static void DemonstratePolymorphism()
    {
        Console.WriteLine();
        Console.WriteLine("Polymorphism demonstration");

        Artist artist = new Artist(1, "Olivia Rodrigo");

        Album album = new Album(1, "GUTS", artist);

        Track track1 = album.AddTrack(
            1, "vampire", 219, Genre.Pop);

        Track track2 = album.AddTrack(
            2, "bad idea right?", 184, Genre.Pop);

        User user = new User(1, "Demo User");

        Playlist playlist = user.CreatePlaylist(
            1, "Favorites");

        playlist.AddTrack(track1);

        // Polymorphism through abstract class

        Console.WriteLine();
        Console.WriteLine("1. Abstract class polymorphism");

        List<MusicCollection> collections = new()
    {
        album,
        playlist
    };

        foreach (MusicCollection collection in collections)
        {
            Console.WriteLine(collection.GetInfo());

            Console.WriteLine(
                $"Total duration: {collection.GetTotalDuration()} sec");
        }

        // Polymorphism through interface

        Console.WriteLine();
        Console.WriteLine("2. Interface polymorphism");

        List<IPlayable> objects = new()
    {
        track1,
        album,
        playlist
    };

        foreach (IPlayable item in objects)
        {
            Console.WriteLine();
            Console.WriteLine($"Object: {item.GetType().Name}");

            item.Play();
            Console.WriteLine("After Play():");
            ShowTracks(album.Tracks);

            item.Pause();
            Console.WriteLine("After Pause():");
            ShowTracks(album.Tracks);

            item.Stop();
            Console.WriteLine("After Stop():");
            ShowTracks(album.Tracks);
        }

        // Standard .NET interface

        Console.WriteLine();
        Console.WriteLine("3. IComparable demonstration");

        List<Track> tracks = new()
    {
        track1,
        track2
    };

        tracks.Sort();

        ShowTracks(tracks);

        Console.WriteLine();
        Console.WriteLine("Demonstration completed.");
    }

    private static void OnPlaybackStateChanged(
        Track track,
        PlaybackState oldState,
        PlaybackState newState)
    {
        Console.WriteLine();
        Console.WriteLine("Event: Playback state changed");
        Console.WriteLine($"Track     : {track.Title}");
        Console.WriteLine($"Old state : {oldState}");
        Console.WriteLine($"New state : {newState}");
        Console.WriteLine();
    }

    private static void OnTrackAdded(Playlist playlist, Track track)
    {
        Console.WriteLine();
        Console.WriteLine("Event: Track added to playlist");
        Console.WriteLine($"Playlist : {playlist.Title}");
        Console.WriteLine($"Track    : {track.Title}");
        Console.WriteLine();
    }

    private static void FilterTracks()
    {
        Console.WriteLine();
        Console.WriteLine("Track filtering");
        Console.WriteLine("1. Filter by genre");
        Console.WriteLine("2. Filter by minimum duration");
        Console.WriteLine("0. Back");

        Console.Write("Choose an option: ");

        Predicate<Track> predicate;

        switch (Console.ReadLine())
        {
            case "1":
                {
                    foreach (Genre genre in Enum.GetValues<Genre>())
                    {
                        Console.WriteLine($"{(int)genre}. {genre}");
                    }

                    Console.Write("Choose genre: ");

                    if (!int.TryParse(Console.ReadLine(), out int genreId)
                        || !Enum.IsDefined(typeof(Genre), genreId))
                    {
                        Console.WriteLine("Invalid genre.");
                        return;
                    }

                    predicate = track => track.Genre == (Genre)genreId;
                    break;
                }

            case "2":
                {
                    int duration = ReadPositiveInt(
                        "Minimum duration in seconds: ");

                    predicate = track => track.DurationSeconds >= duration;
                    break;
                }

            case "0":
                return;

            default:
                Console.WriteLine("Invalid option.");
                return;
        }

        List<Track> results = library.FilterTracks(predicate);

        Console.WriteLine($"Found tracks: {results.Count}");

        ShowTracks(results);
    }

    private static void DemonstrateDelegates()
    {
        Console.WriteLine();
        Console.WriteLine("Delegates demonstration");

        MusicLibrary demoLibrary = new();

        Artist artist = new Artist(1, "Olivia Rodrigo");
        Album album = new Album(1, "GUTS", artist);

        album.AddTrack(1, "vampire", 219, Genre.Pop);
        album.AddTrack(2, "bad idea right?", 184, Genre.Pop);

        demoLibrary.AddArtist(artist);
        demoLibrary.AddAlbum(album);

        // Predicate

        Console.WriteLine();
        Console.WriteLine("1. Predicate<Track>");

        Predicate<Track> filter =
            track => track.DurationSeconds >= 200;

        ShowTracks(demoLibrary.FilterTracks(filter));

        // Action

        Console.WriteLine();
        Console.WriteLine("2. Action<Track>");

        Action<Track> action =
            track => Console.WriteLine($"Title: {track.Title}");

        demoLibrary.ForEachTrack(action);

        // Func

        Console.WriteLine();
        Console.WriteLine("3. Func<Track, int>");

        Func<Track, int> selector =
            track => track.DurationSeconds;

        int total = demoLibrary.CalculateTracksValue(selector);

        Console.WriteLine($"Total duration: {total} sec");

        // Custom delegate

        Console.WriteLine();
        Console.WriteLine("4. Custom delegate TrackFormatter");

        TrackFormatter formatter =
            track => $"{track.Title} ({track.DurationSeconds} sec)";

        foreach (string result in demoLibrary.FormatTracks(formatter))
        {
            Console.WriteLine(result);
        }

        Console.WriteLine();
        Console.WriteLine("Demonstration completed.");
    }

    private static void DemonstrateEvents()
    {
        Console.WriteLine();
        Console.WriteLine("Events demonstration");

        Artist artist = new Artist(1, "Olivia Rodrigo");
        Album album = new Album(1, "GUTS", artist);

        Track track = album.AddTrack(
            1, "vampire", 219, Genre.Pop);

        User user = new User(1, "Demo User");
        Playlist playlist = user.CreatePlaylist(1, "Favorites");

        Console.WriteLine();
        Console.WriteLine("1. PlaybackStateChanged event");

        track.PlaybackStateChanged += OnPlaybackStateChanged;

        track.Play();
        track.Pause();
        track.Stop();

        Console.WriteLine("Unsubscribing from playback event.");

        track.PlaybackStateChanged -= OnPlaybackStateChanged;

        track.Play();

        Console.WriteLine($"Current state: {track.State}");
        Console.WriteLine("No event notification after unsubscribing.");

        track.Stop();

        Console.WriteLine();
        Console.WriteLine("2. TrackAdded event");

        playlist.TrackAdded += OnTrackAdded;

        playlist.AddTrack(track);

        Console.WriteLine("Trying to add the same track again.");

        if (!playlist.AddTrack(track))
        {
            Console.WriteLine("Track already exists in playlist.");
        }

        Console.WriteLine();
        Console.WriteLine("Unsubscribing from playlist event.");

        playlist.TrackAdded -= OnTrackAdded;

        Track secondTrack = album.AddTrack(
            2, "bad idea right?", 184, Genre.Pop);

        playlist.AddTrack(secondTrack);

        Console.WriteLine($"Tracks in playlist: {playlist.Tracks.Count}");
        Console.WriteLine("No event notification after unsubscribing.");

        Console.WriteLine();
        Console.WriteLine("Demonstration completed.");
    }

}
