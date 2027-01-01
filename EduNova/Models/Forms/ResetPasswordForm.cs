using System.ComponentModel.DataAnnotations;

namespace EduNova.Models.Forms;

public class ResetPasswordForm : NewPasswordForm
{
    [Required] public string Username { get; set; } = "";
    [Required] public string RecoveryCode { get; set; } = "";
}