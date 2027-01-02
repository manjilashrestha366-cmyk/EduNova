using System.ComponentModel.DataAnnotations;
using SQLite;

namespace EduNova.Models;

public class AssessmentComponent
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Indexed] public int SubjectId { get; set; }
    [Required] public string Name { get; set; } = "";
    [Range(1, 1000)] public double MaxMarks { get; set; }
    [Range(1, 100)] public double Weightage { get; set; }
}