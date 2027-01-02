using EduNova.Components.Dialogs;
using EduNova.Models;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Pages;

public partial class Subjects
{
    [Inject] private ISubjectService SubjectService { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Subjects> Logger { get; set; } = default!;

    private List<Subject> _subjects = [];
    private string _search = "";

    private IEnumerable<Subject> Filtered => _subjects.Where(s =>
        $"{s.Code} {s.Name}".Contains(_search ?? "", StringComparison.OrdinalIgnoreCase));

    protected override Task OnInitializedAsync() => RunAsync(LoadAsync);

    private async Task LoadAsync() => _subjects = await SubjectService.GetMineAsync();

    private Task OpenFormAsync(int id) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<SubjectDialog> { { d => d.SubjectId, id } };
        var dialog = await DialogService.ShowAsync<SubjectDialog>(
            id == 0 ? "Add subject" : "Edit subject", parameters);
        if (await dialog.Result is { Canceled: false }) await LoadAsync();
    });

    private Task DeleteAsync(Subject subject) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<ConfirmDialog>
        {
            { d => d.Message, $"Delete {subject.Name} and its assessments?" }
        };
        var dialog = await DialogService.ShowAsync<ConfirmDialog>("Confirm delete", parameters);
        if (await dialog.Result is not { Canceled: false }) return;

        await SubjectService.DeleteAsync(subject);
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
            Logger.LogError(ex, "Subject action failed");
            Snackbar.Add("Something went wrong. Please try again.", Severity.Error);
        }
    }
}