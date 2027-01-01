using System.ComponentModel.DataAnnotations;

namespace EduNova.Models.Forms;

public class ChangePasswordForm : NewPasswordForm
{
    [Required] public string CurrentPassword { get; set; } = "";
}