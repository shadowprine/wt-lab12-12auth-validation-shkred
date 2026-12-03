using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WtLab12Music.Razor.Data;
using WtLab12Music.Razor.Models;

namespace WtLab12Music.Razor.Pages.Tracks;

public class DetailsModel(AppDbContext context) : PageModel
{
    public Track? Track { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Track = await context.Tracks.FindAsync(id);
        if (Track is null) return NotFound();
        return Page();
    }
}
