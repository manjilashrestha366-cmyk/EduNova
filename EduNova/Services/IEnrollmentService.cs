using EduNova.Models;

namespace EduNova.Services;

public interface IEnrollmentService
{
    Task EnrolStudentAsync(Student student);
    Task EnrolForSubjectAsync(Subject subject);
}