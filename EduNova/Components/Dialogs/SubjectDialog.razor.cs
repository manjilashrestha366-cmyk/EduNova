using EduNova.Models;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Dialogs;

public partial class SubjectDialog
{
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public int SubjectId { get; set; }
    [Inject] private ISubjectService Subjects { get; set; } = default!;
    [Inject] private ICatalogService Catalog { get; set; } = default!;
    [Inject] private ILogger<SubjectDialog> Logger { get; set; } = default!;

    private Subject _subject = new();
    private List<Programme> _programmes = [];
    private List<Semester> _semesters = [];
    private string? _error;

    protected override Task OnInitializedAsync() => RunAsync(async () =>
    {
        _programmes = await Catalog.GetProgrammesAsync();
        _semesters = await Catalog.GetSemestersAsync();
        if (SubjectId != 0)
            _subject = await Subjects.GetAsync(SubjectId) ?? new Subject();
    });

    private Task SaveAsync() => RunAsync(async () =>
    {
        await Subjects.SaveAsync(_subject);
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
            Logger.LogError(ex, "Subject form failed");
            _error = "Something went wrong. Please try again.";
        }
    }
}