using SQLite;

namespace EduNova.Models;

public class Semester
{
    [PrimaryKey, AutoIncrement]
    public int SemesterId { get; set; }
    public string Name { get; set; } = "";
    public string AcademicYear { get; set; } = "";
}