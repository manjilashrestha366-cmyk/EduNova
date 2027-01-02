using EduNova.Components.Dialogs;
using EduNova.Models;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Pages;

public partial class Students
{
    [Inject] private IStudentService StudentService { get; set; } = default!;
    [Inject] private ICatalogService Catalog { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Students> Logger { get; set; } = default!;

    private List<Student> _students = [];
    private Dictionary<int, string> _programmes = [];
    private readonly Dictionary<int, string> _photos = [];
    private string _search = "";

    private IEnumerable<Student> Filtered => _students.Where(s =>
        s.FullName.Contains(_search ?? "", StringComparison.OrdinalIgnoreCase)
        || s.Id.ToString() == _search);

    protected override Task OnInitializedAsync() => RunAsync(LoadAsync);

    private async Task LoadAsync()
    {
        _programmes = (await Catalog.GetProgrammesAsync()).ToDictionary(p => p.Id, p => p.Name);
        _students = await StudentService.GetAllAsync();

        _photos.Clear();
        foreach (var student in _students)
        {
            var url = await StudentService.GetPhotoUrlAsync(student.PhotoPath);
            if (url is not null) _photos[student.Id] = url;
        }
    }

    private Task OpenFormAsync(int id) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<StudentDialog> { { d => d.StudentId, id } };
        var dialog = await DialogService.ShowAsync<StudentDialog>(
            id == 0 ? "Add student" : "Edit student", parameters);
        if (await dialog.Result is { Canceled: false }) await LoadAsync();
    });

    private Task ToggleAsync(Student student) =>
        RunAsync(() => StudentService.SetActiveAsync(student, !student.IsActive));

    private Task DeleteAsync(Student student) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<ConfirmDialog>
        {
            { d => d.Message, $"Delete {student.FullName} permanently?" }
        };
        var dialog = await DialogService.ShowAsync<ConfirmDialog>("Confirm delete", parameters);
        if (await dialog.Result is not { Canceled: false }) return;

        await StudentService.DeleteAsync(student);
        await LoadAsync();
    });

    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Student action failed");
            Snackbar.Add("Something went wrong. Please try again.", Severity.Error);
        }
    }
}