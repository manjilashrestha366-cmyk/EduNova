using EduNova.Models;
using SQLite;

namespace EduNova.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _connection;
    private readonly Lazy<Task> _initialization;

    public AppDatabase()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "edunova_v2.db3");
       
        _connection = new SQLiteAsyncConnection(path);
        _initialization = new Lazy<Task>(CreateTablesAsync);
    }

    public async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        await _initialization.Value;
        return _connection;
    }

    private async Task CreateTablesAsync()
    {
        await _connection.CreateTableAsync<Teacher>();
        await _connection.CreateTableAsync<Programme>();
        await _connection.CreateTableAsync<Semester>();
        await _connection.CreateTableAsync<Student>();
        await _connection.CreateTableAsync<GradingScheme>();
        await _connection.CreateTableAsync<Subject>();
        await _connection.CreateTableAsync<AssessmentComponent>();
        await _connection.CreateTableAsync<Enrollment>();
    }
}