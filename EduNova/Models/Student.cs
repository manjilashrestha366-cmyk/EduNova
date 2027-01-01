using System.ComponentModel.DataAnnotations;
using SQLite;

namespace EduNova.Models;

public class Student
{
    [PrimaryKey, AutoIncrement] public int Id { get; set; }

    [Indexed, Range(1, int.MaxValue, ErrorMessage = "Select a programme.")]
    public int ProgrammeId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a semester.")]
    public int CurrentSemesterId { get; set; }

    [Required, StringLength(100)] public string FullName { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, Phone] public string Phone { get; set; } = "";
    public string? PhotoPath { get; set; }
    public bool IsActive { get; set; } = true;
}