using EduNova.Models;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Dialogs;

public partial class StudentDialog
{
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public int StudentId { get; set; }
    [Inject] private IStudentService Students { get; set; } = default!;
    [Inject] private ICatalogService Catalog { get; set; } = default!;
    [Inject] private ILogger<StudentDialog> Logger { get; set; } = default!;

    private Student _student = new();
    private List<Programme> _programmes = [];
    private List<Semester> _semesters = [];
    private FileResult? _photo;
    private string _newProgramme = "", _newSemester = "", _newYear = "";
    private string? _photoUrl, _error;

    protected override Task OnInitializedAsync() => RunAsync(async () =>
    {
        _programmes = await Catalog.GetProgrammesAsync();
        _semesters = await Catalog.GetSemestersAsync();
        if (StudentId != 0)
            _student = await Students.GetAsync(StudentId) ?? new Student();
        _photoUrl = await Students.GetPhotoUrlAsync(_student.PhotoPath);
    });

    private Task PickPhotoAsync() => RunAsync(async () =>
    {
        var picked = await FilePicker.Default.PickAsync(
            new PickOptions { FileTypes = FilePickerFileType.Images });
        if (picked is null) return;

        _photo = picked;
        _photoUrl = await Students.GetPhotoUrlAsync(picked.FullPath);
    });

    private Task AddProgrammeAsync() => RunAsync(async () =>
    {
        if (string.IsNullOrWhiteSpace(_newProgramme)) return;

        var programme = await Catalog.AddProgrammeAsync(_newProgramme);
        _programmes = await Catalog.GetProgrammesAsync();
        _student.ProgrammeId = programme.Id;
        _newProgramme = "";
    });

    private Task AddSemesterAsync() => RunAsync(async () =>
    {
        if (string.IsNullOrWhiteSpace(_newSemester) || string.IsNullOrWhiteSpace(_newYear)) return;

        var semester = await Catalog.AddSemesterAsync(_newSemester, _newYear);
        _semesters = await Catalog.GetSemestersAsync();
        _student.CurrentSemesterId = semester.Id;
        _newSemester = _newYear = "";
    });

    private Task SaveAsync() => RunAsync(async () =>
    {
        await Students.SaveAsync(_student, _photo);
        Dialog.Close();
    });

    private async Task RunAsync(Func<Task> action)
    {
        _error = null;
        try
        {
            await action();
        }
        catch (InvalidOperationException ex)
        {
            _error = ex.Message;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Student form failed");
            _error = "Something went wrong. Please try again.";
        }
    }
}