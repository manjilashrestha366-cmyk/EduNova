using EduNova.Models;

namespace EduNova.Services;

public interface IStudentService
{
    Task<List<Student>> GetAllAsync();
    Task<Student?> GetAsync(int id);
    Task SaveAsync(Student student, FileResult? photo);
    Task SetActiveAsync(Student student, bool isActive);
    Task DeleteAsync(Student student);
    Task<string?> GetPhotoUrlAsync(string? path);
}
