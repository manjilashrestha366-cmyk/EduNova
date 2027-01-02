using EduNova.Data;
using EduNova.Models;

namespace EduNova.Services;

/// <summary>Enrols students by programme and current semester.</summary>
public class EnrollmentService(AppDatabase database) : IEnrollmentService
{
    public async Task EnrolStudentAsync(Student student)
    {
        if (!student.IsActive) return;

        var programmeId = student.ProgrammeId;
        var semesterId = student.CurrentSemesterId;
        var db = await database.GetConnectionAsync();
        var subjects = await db.Table<Subject>()
            .Where(s => s.ProgrammeId == programmeId && s.SemesterId == semesterId)
            .ToListAsync();

        foreach (var subject in subjects)
            await AddIfMissingAsync(student.Id, subject.Id);
    }

    public async Task EnrolForSubjectAsync(Subject subject)
    {
        var programmeId = subject.ProgrammeId;
        var semesterId = subject.SemesterId;
        var db = await database.GetConnectionAsync();
        var students = await db.Table<Student>()
            .Where(s => s.ProgrammeId == programmeId && s.CurrentSemesterId == semesterId && s.IsActive)
            .ToListAsync();

        foreach (var student in students)
            await AddIfMissingAsync(student.Id, subject.Id);
    }

    private async Task AddIfMissingAsync(int studentId, int subjectId)
    {
        var db = await database.GetConnectionAsync();
        var count = await db.Table<Enrollment>()
            .Where(e => e.StudentId == studentId && e.SubjectId == subjectId)
            .CountAsync();
        if (count == 0)
            await db.InsertAsync(new Enrollment { StudentId = studentId, SubjectId = subjectId });
    }
}