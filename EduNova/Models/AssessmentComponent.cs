using SQLite;

namespace EduNova.Models;

public class AssessmentComponent
{
    [PrimaryKey, AutoIncrement]
    public int AssessmentId { get; set; }
    [Indexed]
    public int SubjectId { get; set; }
    public string Name { get; set; } = "";
    public double MaxMarks { get; set; }
    public double Weightage { get; set; }
}