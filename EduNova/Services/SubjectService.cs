using EduNova.Data;
using EduNova.Models;

namespace EduNova.Services;

public class SubjectService(AppDatabase database, IAuthService auth, IEnrollmentService enrollments)
    : ISubjectService
{
    private int TeacherId => auth.CurrentTeacher?.Id
        ?? throw new InvalidOperationException("Please log in again.");

    public async Task<List<Subject>> GetMineAsync()
    {
        var teacherId = TeacherId;
        var db = await database.GetConnectionAsync();
        return await db.Table<Subject>().Where(s => s.TeacherId == teacherId).ToListAsync();
    }

    public async Task<Subject?> GetAsync(int id) =>
        (await GetMineAsync()).FirstOrDefault(s => s.Id == id);

    public async Task SaveAsync(Subject subject)
    {
        subject.Code = subject.Code.Trim().ToUpperInvariant();
        subject.Name = subject.Name.Trim();
        subject.TeacherId = TeacherId;

        var mine = await GetMineAsync();
        if (mine.Any(s => s.Id != subject.Id && s.Code == subject.Code
                && s.SemesterId == subject.SemesterId && s.ProgrammeId == subject.ProgrammeId))
            throw new InvalidOperationException("This subject already exists.");

        var db = await database.GetConnectionAsync();
        var old = mine.FirstOrDefault(s => s.Id == subject.Id);
        if (old is not null
            && (old.SemesterId != subject.SemesterId || old.ProgrammeId != subject.ProgrammeId))
        {
            var id = subject.Id;
            if (await db.Table<Enrollment>().Where(e => e.SubjectId == id).CountAsync() > 0)
                throw new InvalidOperationException("Students are enrolled, so programme and semester cannot change.");
        }

        if (subject.GradingSchemeId == 0) subject.GradingSchemeId = await GetDefaultSchemeIdAsync();

        if (subject.Id == 0) await db.InsertAsync(subject);
        else await db.UpdateAsync(subject);

        await enrollments.EnrolForSubjectAsync(subject);
    }

    public async Task DeleteAsync(Subject subject)
    {
        var id = subject.Id;
        var db = await database.GetConnectionAsync();
        await db.Table<Enrollment>().DeleteAsync(e => e.SubjectId == id);
        await db.Table<AssessmentComponent>().DeleteAsync(c => c.SubjectId == id);
        await db.DeleteAsync(subject);
    }

    public async Task<List<AssessmentComponent>> GetComponentsAsync(int subjectId)
    {
        var db = await database.GetConnectionAsync();
        return await db.Table<AssessmentComponent>().Where(c => c.SubjectId == subjectId).ToListAsync();
    }

    public async Task SaveComponentAsync(AssessmentComponent component)
    {
        component.Name = component.Name.Trim();
        var others = (await GetComponentsAsync(component.SubjectId))
            .Where(c => c.Id != component.Id)
            .ToList();

        if (others.Any(c => c.Name.Equals(component.Name, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("This assessment already exists.");
        if (others.Sum(c => c.Weightage) + component.Weightage > 100)
            throw new InvalidOperationException("Total weightage cannot be more than 100%.");

        var db = await database.GetConnectionAsync();
        if (component.Id == 0) await db.InsertAsync(component);
        else await db.UpdateAsync(component);
    }

    public async Task DeleteComponentAsync(AssessmentComponent component)
    {
        var db = await database.GetConnectionAsync();
        await db.DeleteAsync(component);
    }

    private async Task<int> GetDefaultSchemeIdAsync()
    {
        var db = await database.GetConnectionAsync();
        var scheme = await db.Table<GradingScheme>().FirstOrDefaultAsync();
        if (scheme is not null) return scheme.Id;

        scheme = new GradingScheme { Name = "Standard" };
        await db.InsertAsync(scheme);
        return scheme.Id;
    }
}