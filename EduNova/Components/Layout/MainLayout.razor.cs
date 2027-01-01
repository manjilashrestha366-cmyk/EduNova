using EduNova.Services;
using Microsoft.AspNetCore.Components;

namespace EduNova.Components.Layout;

public partial class MainLayout : IDisposable
{
    [Inject] private IAuthService Auth { get; set; } = default!;

    protected override void OnInitialized() => Auth.StateChanged += Refresh;

    private void Refresh() => InvokeAsync(StateHasChanged);

    public void Dispose() => Auth.StateChanged -= Refresh;
}