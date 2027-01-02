using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace EduNova.Components.Dialogs;

public partial class ConfirmDialog
{
    [CascadingParameter] private IMudDialogInstance Dialog { get; set; } = default!;
    [Parameter] public string Message { get; set; } = "";
}