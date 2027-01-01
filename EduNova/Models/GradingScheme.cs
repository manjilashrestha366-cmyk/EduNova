using SQLite;

namespace EduNova.Models;

public class GradingScheme
{
    [PrimaryKey, AutoIncrement]
    public int GradingSchemeId { get; set; }
    public string Name { get; set; } = "";
}