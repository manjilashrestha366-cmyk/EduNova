using SQLite;

namespace EduNova.Models;

public class Enrollment
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    [Indexed(Name = "UX_Enrollment", Order = 1, Unique = true)]
    public int StudentId { get; set; }

    [Indexed(Name = "UX_Enrollment", Order = 2, Unique = true)]
    public int SubjectId { get; set; }
}