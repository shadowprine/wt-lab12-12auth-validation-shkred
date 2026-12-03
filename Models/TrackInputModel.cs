using System.ComponentModel.DataAnnotations;

namespace WtLab12Music.Razor.Models;

public class TrackInputModel
{
    [Display(Name = "Название трека")]
    [Required(ErrorMessage = "Укажите название трека.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 80 символов.")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Исполнитель")]
    [Required(ErrorMessage = "Укажите исполнителя.")]
    [StringLength(80, ErrorMessage = "Имя исполнителя не должно превышать 80 символов.")]
    public string ArtistName { get; set; } = string.Empty;

    [Display(Name = "Альбом")]
    [Required(ErrorMessage = "Укажите альбом.")]
    [StringLength(80, ErrorMessage = "Название альбома не должно превышать 80 символов.")]
    public string AlbumTitle { get; set; } = string.Empty;

    [Display(Name = "Жанр")]
    [Required(ErrorMessage = "Укажите жанр.")]
    [StringLength(40, ErrorMessage = "Название жанра не должно превышать 40 символов.")]
    public string Genre { get; set; } = string.Empty;

    [Display(Name = "Длительность, секунд")]
    [Range(1, 3600, ErrorMessage = "Длительность должна быть от 1 до 3600 секунд.")]
    public int DurationSeconds { get; set; } = 180;

    [Display(Name = "Год выпуска")]
    [Range(1950, 2100, ErrorMessage = "Укажите корректный год выпуска.")]
    public int ReleaseYear { get; set; } = 2026;

    [Display(Name = "Тип записи")]
    [Required(ErrorMessage = "Выберите тип записи.")]
    public string TrackType { get; set; } = "Студийная запись";

    [Display(Name = "Обложка альбома")]
    [Required(ErrorMessage = "Выберите обложку.")]
    [RegularExpression("^/images/covers/[a-z0-9-]+\\.svg$", ErrorMessage = "Выберите обложку из списка.")]
    public string CoverImage { get; set; } = "/images/covers/default.svg";

    [Display(Name = "Доступен в каталоге")]
    public bool IsAvailable { get; set; } = true;

    [Display(Name = "Описание трека")]
    [StringLength(500, ErrorMessage = "Описание не должно превышать 500 символов.")]
    public string? Description { get; set; }

    public void ApplyTo(Track track)
    {
        track.Title = Title.Trim();
        track.ArtistName = ArtistName.Trim();
        track.AlbumTitle = AlbumTitle.Trim();
        track.Genre = Genre.Trim();
        track.DurationSeconds = DurationSeconds;
        track.ReleaseYear = ReleaseYear;
        track.TrackType = TrackType;
        track.CoverImage = CoverImage;
        track.IsAvailable = IsAvailable;
        track.Description = Description?.Trim() ?? string.Empty;
    }

    public static TrackInputModel FromTrack(Track track) => new()
    {
        Title = track.Title,
        ArtistName = track.ArtistName,
        AlbumTitle = track.AlbumTitle,
        Genre = track.Genre,
        DurationSeconds = track.DurationSeconds,
        ReleaseYear = track.ReleaseYear,
        TrackType = track.TrackType,
        CoverImage = track.CoverImage,
        IsAvailable = track.IsAvailable,
        Description = track.Description
    };
}
