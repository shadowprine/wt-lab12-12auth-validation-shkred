using WtLab12Music.Razor.Models;
namespace WtLab12Music.Razor.Data;
internal static class SeedTracks
{
    public static Track[] All => new Track[]
    {
        new Track { Id = 1, Title = "City Lights", ArtistName = "Neon Horizon", AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 214, IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2024, CoverImage = "/images/covers/city-lights.svg" },
        new Track { Id = 2, Title = "Blue Waves", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 203, IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2023, CoverImage = "/images/covers/blue-waves.svg" },
        new Track { Id = 3, Title = "Night Drive Live", ArtistName = "Neon Horizon", AlbumTitle = "City Lights", Genre = "Electronic", DurationSeconds = 312, IsAvailable = true, TrackType = "Концертная запись", ReleaseYear = 2025, CoverImage = "/images/covers/night-drive.svg" },
        new Track { Id = 4, Title = "Blue Waves Remix", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 226, IsAvailable = true, TrackType = "Ремикс", ReleaseYear = 2025, CoverImage = "/images/covers/blue-waves-remix.svg" },
        new Track { Id = 5, Title = "First Light", ArtistName = "The Echoes", AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 185, IsAvailable = true, TrackType = "Обычный трек", ReleaseYear = 2022, CoverImage = "/images/covers/first-light.svg" },
        new Track { Id = 6, Title = "Golden Hour", ArtistName = "Luna Vale", AlbumTitle = "Blue Waves", Genre = "Pop", DurationSeconds = 198, IsAvailable = true, TrackType = "Студийная запись", ReleaseYear = 2024, CoverImage = "/images/covers/golden-hour.svg" },
        new Track { Id = 7, Title = "Northern Sky", ArtistName = "The Echoes", AlbumTitle = "First Light", Genre = "Rock", DurationSeconds = 275, IsAvailable = false, TrackType = "Концертная запись", ReleaseYear = 2021, CoverImage = "/images/covers/northern-sky.svg" }
    };
}
