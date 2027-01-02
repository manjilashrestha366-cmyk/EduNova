using EduNova.Models;

namespace EduNova.Services;

public interface ICatalogService
{
    Task<List<Programme>> GetProgrammesAsync();
    Task<Programme> AddProgrammeAsync(string name);
    Task<List<Semester>> GetSemestersAsync();
    Task<Semester> AddSemesterAsync(string name, string academicYear);
}