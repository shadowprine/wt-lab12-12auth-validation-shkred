using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WtLab12Music.Razor.Data;
using WtLab12Music.Razor.Models;
namespace WtLab12Music.Razor.Pages;
public class LoginModel(AppDbContext context, IPasswordHasher<User> hasher) : PageModel
{
    [BindProperty, Required(ErrorMessage = "Введите логин")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Логин должен содержать от 3 до 50 символов")]
    public string Login { get; set; } = string.Empty;
    [BindProperty, Required(ErrorMessage = "Введите пароль")]
    [StringLength(100, MinimumLength = 4, ErrorMessage = "Пароль должен содержать не менее 4 символов")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
    public IActionResult OnGet() => HttpContext.Session.GetString("UserLogin") is null ? Page() : RedirectToPage("/Profile");
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        var user = await context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Login == Login);
        if (user is null || hasher.VerifyHashedPassword(user, user.Password, Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError(string.Empty, "Неверный логин или пароль.");
            return Page();
        }
        HttpContext.Session.Clear();
        HttpContext.Session.SetString("UserLogin", user.Login);
        return RedirectToPage("/Profile");
    }
}
