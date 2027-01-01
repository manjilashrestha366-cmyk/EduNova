using System.ComponentModel.DataAnnotations;

namespace EduNova.Models.Forms;

public class RegisterForm : NewPasswordForm
{
    [Required] public string Name { get; set; } = "";
    [Required] public string Username { get; set; } = "";
}