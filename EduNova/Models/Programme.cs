using SQLite;

namespace EduNova.Models;

public class Programme
{
    [PrimaryKey, AutoIncrement, Column("programme_id")]
    public int Id { get; set; }

    public string Name { get; set; } = "";
}