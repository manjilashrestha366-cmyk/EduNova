using SQLite;

namespace EduNova.Models;

public class Semester
{
    [PrimaryKey, AutoIncrement, Column("semester_id")]
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string AcademicYear { get; set; } = "";
}