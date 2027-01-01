using SQLite;

namespace EduNova.Models;

public class Programme
{
    [PrimaryKey, AutoIncrement]
    public int ProgrammeId { get; set; }
    public string Name { get; set; } = "";
}