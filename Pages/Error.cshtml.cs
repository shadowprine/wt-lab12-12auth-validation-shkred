using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WtLab12Music.Razor.Pages;

public class ErrorModel : PageModel
{
    public int StatusCode { get; private set; } = 500;

    public void OnGet(int statusCode = 500)
    {
        StatusCode = statusCode;
    }
}
