using SQLite;

namespace EduNova.Models;

public class Teacher
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    public string Name { get; set; } = "";
    [Unique] public string Username { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string PasswordSalt { get; set; } = "";
    public string RecoveryCodeHash { get; set; } = "";
}