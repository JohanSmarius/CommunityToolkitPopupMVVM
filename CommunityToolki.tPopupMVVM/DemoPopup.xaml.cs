using CommunityToolkit.Maui.Views;
using CommunityToolkitPopupMVVM.ViewModels;

namespace CommunityToolkitPopupMVVM;

public partial class DemoPopup : Popup
{
	public DemoPopup(PopupViewModel popupViewModel)
	{
		InitializeComponent();
		BindingContext = popupViewModel;
    }
}