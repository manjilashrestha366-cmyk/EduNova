using System.ComponentModel.DataAnnotations;

namespace EduNova.Models.Forms;

public class NewPasswordForm
{
    [Required, MinLength(6, ErrorMessage = "Use at least 6 characters.")]
    public string Password { get; set; } = "";

    [Compare(nameof(Password), ErrorMessage = "Passwords do not match.")]
    public string Confirm { get; set; } = "";
}