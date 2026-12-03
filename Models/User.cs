using System.ComponentModel.DataAnnotations;
namespace WtLab12Music.Razor.Models;
public class User
{
    public int Id { get; set; }
    [Required, StringLength(50)]
    public string Login { get; set; } = string.Empty;
    // Password contains a salted Identity password hash, not plaintext.
    [Required, StringLength(100, MinimumLength = 4)]
    public string Password { get; set; } = string.Empty;
}
