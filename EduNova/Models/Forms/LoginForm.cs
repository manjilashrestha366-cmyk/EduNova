using System.ComponentModel.DataAnnotations;

namespace EduNova.Models.Forms;

public class LoginForm
{
    [Required] public string Password { get; set; } = "";
}