using System.ComponentModel.DataAnnotations;
using SQLite;

namespace EduNova.Models;

public class GradingScheme
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Required] public string Name { get; set; } = "";
}