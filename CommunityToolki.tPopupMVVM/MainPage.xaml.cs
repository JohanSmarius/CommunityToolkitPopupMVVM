using CommunityToolkit.Maui;
using CommunityToolkitPopupMVVM.ViewModels;

namespace CommunityToolkitPopupMVVM
{
    public partial class MainPage : ContentPage
    {
        private readonly PopupState _popupState;
        int count = 0;

        public MainPage(IPopupService popupService, PopupState popupState, MainPageViewModel mainPageViewModel)
        {
            InitializeComponent();
            BindingContext = mainPageViewModel;
        }
    }
}
