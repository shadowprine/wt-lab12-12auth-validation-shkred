using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab12Music.Razor.Data;
using WtLab12Music.Razor.Models;

namespace WtLab12Music.Razor.Pages;

public class IndexModel(AppDbContext context) : PageModel
{
    public int TotalTracks { get; private set; }
    public int TotalArtists { get; private set; }
    public int TotalGenres { get; private set; }
    public IReadOnlyList<Track> FeaturedTracks { get; private set; } = Array.Empty<Track>();

    public async Task OnGetAsync()
    {
        var tracks = await context.Tracks.AsNoTracking().OrderBy(t => t.Id).ToListAsync();
        TotalTracks = tracks.Count;
        TotalArtists = tracks.Select(track => track.ArtistName).Distinct().Count();
        TotalGenres = tracks.Select(track => track.Genre).Distinct().Count();
        FeaturedTracks = tracks.Where(track => track.IsAvailable).Take(3).ToList();
    }
}
