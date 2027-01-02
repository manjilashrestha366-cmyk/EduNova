using EduNova.Data;
using EduNova.Models;

namespace EduNova.Services;

public class StudentService(AppDatabase database, IEnrollmentService enrollments) : IStudentService
{
    private const long MaxPhotoBytes = 2 * 1024 * 1024;

    public async Task<List<Student>> GetAllAsync()
    {
        var db = await database.GetConnectionAsync();
        return await db.Table<Student>().OrderBy(s => s.FullName).ToListAsync();
    }

    public async Task<Student?> GetAsync(int id)
    {
        var db = await database.GetConnectionAsync();
        return await db.FindAsync<Student>(id);
    }

    public async Task SaveAsync(Student student, FileResult? photo)
    {
        var db = await database.GetConnectionAsync();
        student.FullName = student.FullName.Trim();
        student.Email = student.Email.Trim().ToLowerInvariant();

        var email = student.Email;
        var id = student.Id;
        if (await db.Table<Student>().Where(s => s.Email == email && s.Id != id).CountAsync() > 0)
            throw new InvalidOperationException("A student with this email already exists.");

        var oldPhoto = student.PhotoPath;
        if (photo is not null) student.PhotoPath = await CopyPhotoAsync(photo);

        if (student.Id == 0) await db.InsertAsync(student);
        else await db.UpdateAsync(student);

        if (photo is not null) DeleteFile(oldPhoto);
        await enrollments.EnrolStudentAsync(student);
    }

    public async Task SetActiveAsync(Student student, bool isActive)
    {
        var db = await database.GetConnectionAsync();
        student.IsActive = isActive;
        await db.UpdateAsync(student);
        await enrollments.EnrolStudentAsync(student);
    }

    public async Task DeleteAsync(Student student)
    {
        var id = student.Id;
        var db = await database.GetConnectionAsync();
        await db.Table<Enrollment>().DeleteAsync(e => e.StudentId == id);
        await db.DeleteAsync(student);
        DeleteFile(student.PhotoPath);
    }

    public async Task<string?> GetPhotoUrlAsync(string? path)
    {
        if (path is null || !File.Exists(path)) return null;
        var bytes = await File.ReadAllBytesAsync(path);
        var type = Path.GetExtension(path).ToLowerInvariant() == ".png" ? "png" : "jpeg";
        return $"data:image/{type};base64,{Convert.ToBase64String(bytes)}";
    }

    private static async Task<string> CopyPhotoAsync(FileResult photo)
    {
        await using var source = await photo.OpenReadAsync();
        using var buffer = new MemoryStream();
        await source.CopyToAsync(buffer);
        if (buffer.Length > MaxPhotoBytes)
            throw new InvalidOperationException("The picture must be smaller than 2 MB.");

        var folder = Path.Combine(FileSystem.AppDataDirectory, "photos");
        Directory.CreateDirectory(folder);
        var path = Path.Combine(folder, $"{Guid.NewGuid()}{Path.GetExtension(photo.FileName)}");
        await File.WriteAllBytesAsync(path, buffer.ToArray());
        return path;
    }

    private static void DeleteFile(string? path)
    {
        if (path is not null && File.Exists(path)) File.Delete(path);
    }
}