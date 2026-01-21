using CommunityToolkit.Maui;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CommunityToolkitPopupMVVM.ViewModels;

public partial class PopupViewModel : ObservableObject
{
    readonly INavigation navigation = Application.Current?.Windows[0].Page?.Navigation ??
                                      throw new InvalidOperationException("Unable to locate INavigation");
    private readonly IPopupService _popupService;
    private readonly PopupState _popupState;

    [ObservableProperty]
    public partial string Name { get; set; } = "Some name";

    public PopupViewModel(IPopupService popupService, PopupState popupState)
    {
        _popupService = popupService;
        _popupState = popupState;
        Name = popupState.Name;
    }

    [RelayCommand]
    private async Task Close(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        UpdatePopupState();

        await _popupService.ClosePopupAsync<bool>(navigation, false, token);

    }

    [RelayCommand]
    private async Task Logout(CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        UpdatePopupState();

        await _popupService.ClosePopupAsync<bool>(navigation, true, token);
    }

    private void UpdatePopupState()
    {
        _popupState.Name = Name;
    }

}