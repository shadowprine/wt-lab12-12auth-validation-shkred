using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab12Music.Razor.Data;
using WtLab12Music.Razor.Models;

namespace WtLab12Music.Razor.Pages.Tracks;

public class IndexModel(AppDbContext context) : PageModel
{
    public IReadOnlyList<Track> Tracks { get; private set; } = Array.Empty<Track>();
    public IReadOnlyList<string> Genres { get; private set; } = Array.Empty<string>();
    public string? SearchTerm { get; private set; }
    public string? SelectedGenre { get; private set; }
    public int TotalCount { get; private set; }
    public int AvailableCount { get; private set; }

    [Microsoft.AspNetCore.Mvc.BindProperty(SupportsGet = true)]
    public string? Search { get; set; }
    public async Task OnGetAsync(string? genre)
    {
        var all = context.Tracks.AsNoTracking();
        TotalCount = await all.CountAsync();
        AvailableCount = await all.CountAsync(t => t.IsAvailable);
        Genres = await all.Select(t => t.Genre).Distinct().OrderBy(x => x).ToListAsync();
        SearchTerm = Search?.Trim();
        SelectedGenre = genre;
        IQueryable<Track> query = all;
        if (!string.IsNullOrWhiteSpace(SearchTerm))
        {
            var term = SearchTerm.ToLowerInvariant();
            query = query.Where(t => t.Title.ToLower().Contains(term) ||
                t.ArtistName.ToLower().Contains(term) || t.AlbumTitle.ToLower().Contains(term));
        }
        if (!string.IsNullOrWhiteSpace(SelectedGenre))
            query = query.Where(t => t.Genre == SelectedGenre);
        Tracks = await query.OrderBy(t => t.Id).ToListAsync();
    }
}
