using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using CommunityToolkitPopupMVVM;
using CommunityToolkitPopupMVVM.ViewModels;
using PopupViewModel = CommunityToolkitPopupMVVM.ViewModels.PopupViewModel;

namespace CommunityToolkitPopupMVVM
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
#if ANDROID || IOS || MACCATALYST || TIZEN || WINDOWS
            .UseMauiCommunityToolkit()
#endif
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            builder.Services.AddTransient<MainPageViewModel>();
            builder.Services.AddSingleton<PopupState>();
            builder.Services.AddTransientPopup<DemoPopup, PopupViewModel>();

            return builder.Build();
        }
    }
}
