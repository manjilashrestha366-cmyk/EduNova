using System.ComponentModel.DataAnnotations;

namespace EduNova.Models.Forms;

public class ResetPasswordForm : NewPasswordForm
{
    [Required] public string RecoveryCode { get; set; } = "";
}