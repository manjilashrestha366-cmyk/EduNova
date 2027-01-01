using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace EduNova.Components.Shared;

public partial class PasswordField
{
    [Parameter] public string Value { get; set; } = "";
    [Parameter] public EventCallback<string> ValueChanged { get; set; }
    [Parameter] public Expression<Func<string>>? For { get; set; }
    [Parameter] public string Label { get; set; } = "Password";

    private bool _isVisible;

    private void Toggle() => _isVisible = !_isVisible;
}