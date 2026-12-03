using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab12Music.Razor.Data;
using WtLab12Music.Razor.Models;

namespace WtLab12Music.Razor.Pages.Tracks;

public class DeleteModel(AppDbContext context) : PageModel
{
    [BindProperty]
    public int Id { get; set; }

    public Track? Track { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Track = await context.Tracks.FindAsync(id);
        if (Track is null) return NotFound();
        Id = id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Track? track = await context.Tracks.FindAsync(Id);
        if (track is null) return NotFound();
        context.Tracks.Remove(track);
        await context.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Трек «{track.Title}» удалён из медиатеки.";
        return RedirectToPage("./Index");
    }
}
