using EduNova.Data;
using EduNova.Models;

namespace EduNova.Services;

public class CatalogService(AppDatabase database) : ICatalogService
{
    public async Task<List<Programme>> GetProgrammesAsync()
    {
        var db = await database.GetConnectionAsync();
        return await db.Table<Programme>().OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Programme> AddProgrammeAsync(string name)
    {
        var trimmed = name.Trim();
        var existing = (await GetProgrammesAsync())
            .FirstOrDefault(p => p.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase));
        if (existing is not null) return existing;

        var programme = new Programme { Name = trimmed };
        var db = await database.GetConnectionAsync();
        await db.InsertAsync(programme);
        return programme;
    }

    public async Task<List<Semester>> GetSemestersAsync()
    {
        var db = await database.GetConnectionAsync();
        return await db.Table<Semester>().OrderBy(s => s.AcademicYear).ToListAsync();
    }

    public async Task<Semester> AddSemesterAsync(string name, string academicYear)
    {
        var existing = (await GetSemestersAsync()).FirstOrDefault(s =>
            s.Name.Equals(name.Trim(), StringComparison.OrdinalIgnoreCase)
            && s.AcademicYear == academicYear.Trim());
        if (existing is not null) return existing;

        var semester = new Semester { Name = name.Trim(), AcademicYear = academicYear.Trim() };
        var db = await database.GetConnectionAsync();
        await db.InsertAsync(semester);
        return semester;
    }
}