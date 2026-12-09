using maui_questionnaire.ViewModels;

namespace maui_questionnaire;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        var viewModel = new MainPageViewModel();
        viewModel.ValidationFailed += OnValidationFailed;
        BindingContext = viewModel;
    }

    private async void OnValidationFailed(string message)
    {
        await DisplayAlertAsync("Проверьте анкету", message, "Хорошо");
    }
}
