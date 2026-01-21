using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Maui;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CommunityToolkitPopupMVVM.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    readonly INavigation navigation = Application.Current?.Windows[0].Page?.Navigation ??
                                      throw new InvalidOperationException("Unable to locate INavigation");

    private readonly IPopupService _popupService;
    private readonly PopupState _popupState;

    public MainPageViewModel(IPopupService popupService, PopupState popupState)
    {
        _popupService = popupService;
        _popupState = popupState;
    }

    [RelayCommand]
    private async Task ShowPopup()
    {
        _popupState.Name = $"John Doe {DateTime.Now:HH:mm:ss}";

        IPopupOptions popupOptions = new PopupOptions
        {
        };

        await _popupService.ShowPopupAsync<DemoPopup>(navigation, popupOptions);

        await Shell.Current.DisplayAlertAsync("Name", _popupState.Name, "Close");
    }

}