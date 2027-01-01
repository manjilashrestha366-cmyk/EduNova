using System.ComponentModel.DataAnnotations;
using SQLite;

namespace EduNova.Models;

public class Subject
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a semester.")]
    public int SemesterId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a programme.")]
    public int ProgrammeId { get; set; }

    [Indexed] public int TeacherId { get; set; }
    public int GradingSchemeId { get; set; }

    [Required] public string Code { get; set; } = "";
    [Required] public string Name { get; set; } = "";
    [Range(1, 60)] public int CreditHours { get; set; } = 15;
}