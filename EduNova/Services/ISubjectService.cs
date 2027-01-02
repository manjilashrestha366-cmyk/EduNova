using EduNova.Models;

namespace EduNova.Services;

public interface ISubjectService
{
    Task<List<Subject>> GetMineAsync();
    Task<Subject?> GetAsync(int id);
    Task SaveAsync(Subject subject);
    Task DeleteAsync(Subject subject);
    Task<List<AssessmentComponent>> GetComponentsAsync(int subjectId);
    Task SaveComponentAsync(AssessmentComponent component);
    Task DeleteComponentAsync(AssessmentComponent component);
}