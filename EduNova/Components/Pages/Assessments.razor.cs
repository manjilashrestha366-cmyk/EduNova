using EduNova.Components.Dialogs;
using EduNova.Models;
using EduNova.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using MudBlazor;

namespace EduNova.Components.Pages;

public partial class Assessments
{
    [Parameter] public int SubjectId { get; set; }
    [Inject] private ISubjectService SubjectService { get; set; } = default!;
    [Inject] private IDialogService DialogService { get; set; } = default!;
    [Inject] private ISnackbar Snackbar { get; set; } = default!;
    [Inject] private ILogger<Assessments> Logger { get; set; } = default!;

    private Subject? _subject;
    private List<AssessmentComponent> _components = [];
    private AssessmentComponent _form = new();

    private double Total => _components.Sum(c => c.Weightage);

    protected override Task OnParametersSetAsync() => RunAsync(async () =>
    {
        _subject = await SubjectService.GetAsync(SubjectId);
        await LoadAsync();
        ClearForm();
    });

    private async Task LoadAsync() =>
        _components = await SubjectService.GetComponentsAsync(SubjectId);

    private void ClearForm() => _form = new AssessmentComponent { SubjectId = SubjectId };

    private void Edit(AssessmentComponent item) => _form = new AssessmentComponent
    {
        Id = item.Id,
        SubjectId = item.SubjectId,
        Name = item.Name,
        MaxMarks = item.MaxMarks,
        Weightage = item.Weightage
    };

    private Task SaveAsync() => RunAsync(async () =>
    {
        await SubjectService.SaveComponentAsync(_form);
        ClearForm();
        await LoadAsync();
    });

    private Task DeleteAsync(AssessmentComponent item) => RunAsync(async () =>
    {
        var parameters = new DialogParameters<ConfirmDialog>
        {
            { d => d.Message, $"Delete {item.Name}?" }
        };
        var dialog = await DialogService.ShowAsync<ConfirmDialog>("Confirm delete", parameters);
        if (await dialog.Result is not { Canceled: false }) return;

        await SubjectService.DeleteComponentAsync(item);
        ClearForm();
        await LoadAsync();
    });

    private async Task RunAsync(Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (InvalidOperationException ex)
        {
            Snackbar.Add(ex.Message, Severity.Error);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Assessment action failed");
            Snackbar.Add("Something went wrong. Please try again.", Severity.Error);
        }
    }
}