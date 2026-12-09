using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace maui_questionnaire.ViewModels;

public class MainPageViewModel : INotifyPropertyChanged
{
    private const double InitialHours = 8;
    private const string InitialPlatform = "Компьютер (PC)";
    private const string InitialResultText = "Результат появится здесь";

    private string _name = string.Empty;
    private string _ageText = string.Empty;
    private string _selectedPlatform = InitialPlatform;
    private string? _selectedGenre;
    private bool _likesStoryGames;
    private bool _likesPlayingWithFriends;
    private bool _receiveRecommendations;
    private string _favoriteGames = string.Empty;
    private double _hoursPerWeek = InitialHours;
    private DateTime? _lastSessionDate = DateTime.Today;
    private string _resultText = InitialResultText;
    private bool _isResultVisible;

    public MainPageViewModel()
    {
        ShowResultCommand = new Command(ShowResult);
        ClearCommand = new Command(Clear);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event Action<string>? ValidationFailed;

    public IReadOnlyList<string> Genres { get; } = new List<string>
    {
        "Приключения",
        "Шутеры",
        "Стратегии",
        "RPG",
        "Гонки",
        "MOBA",
        "Симуляторы",
        "Головоломки",
        "Спортивные игры"
    };

    public DateTime MinimumSessionDate { get; } = new(2000, 1, 1);
    public DateTime MaximumSessionDate => DateTime.Today;

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string AgeText
    {
        get => _ageText;
        set => SetProperty(ref _ageText, value);
    }

    public string SelectedPlatform
    {
        get => _selectedPlatform;
        set => SetProperty(ref _selectedPlatform, value);
    }

    public string? SelectedGenre
    {
        get => _selectedGenre;
        set => SetProperty(ref _selectedGenre, value);
    }

    public bool LikesStoryGames
    {
        get => _likesStoryGames;
        set => SetProperty(ref _likesStoryGames, value);
    }

    public bool LikesPlayingWithFriends
    {
        get => _likesPlayingWithFriends;
        set => SetProperty(ref _likesPlayingWithFriends, value);
    }

    public bool ReceiveRecommendations
    {
        get => _receiveRecommendations;
        set => SetProperty(ref _receiveRecommendations, value);
    }

    public string FavoriteGames
    {
        get => _favoriteGames;
        set => SetProperty(ref _favoriteGames, value);
    }

    public double HoursPerWeek
    {
        get => _hoursPerWeek;
        set => SetProperty(ref _hoursPerWeek, value);
    }

    public DateTime? LastSessionDate
    {
        get => _lastSessionDate;
        set => SetProperty(ref _lastSessionDate, value);
    }

    public string ResultText
    {
        get => _resultText;
        private set => SetProperty(ref _resultText, value);
    }

    public bool IsResultVisible
    {
        get => _isResultVisible;
        private set => SetProperty(ref _isResultVisible, value);
    }

    public ICommand ShowResultCommand { get; }
    public ICommand ClearCommand { get; }

    private void ShowResult()
    {
        var trimmedName = Name.Trim();

        if (string.IsNullOrWhiteSpace(trimmedName))
        {
            ValidationFailed?.Invoke("Введите имя.");
            return;
        }

        if (!int.TryParse(AgeText, out var age) || age <= 0)
        {
            ValidationFailed?.Invoke("Возраст должен быть целым положительным числом.");
            return;
        }

        var genre = SelectedGenre ?? "Не указано";
        var preferences = GetPreferences();
        var recommendations = ReceiveRecommendations ? "Да" : "Нет";
        var favoriteGames = string.IsNullOrWhiteSpace(FavoriteGames)
            ? "Не указано"
            : FavoriteGames.Trim();
        var hours = Math.Round(HoursPerWeek);
        var lastSession = LastSessionDate?.ToString("dd.MM.yyyy") ?? "Не указано";

        ResultText =
            $"Имя: {trimmedName}\n" +
            $"Возраст: {age}\n" +
            $"Платформа: {SelectedPlatform}\n" +
            $"Любимый жанр: {genre}\n" +
            $"Предпочтения: {preferences}\n" +
            $"Получать рекомендации: {recommendations}\n" +
            $"Любимые игры: {favoriteGames}\n" +
            $"Часов игры в неделю: {hours:F0}\n" +
            $"Последняя игровая сессия: {lastSession}";

        IsResultVisible = true;
    }

    private void Clear()
    {
        Name = string.Empty;
        AgeText = string.Empty;
        SelectedPlatform = InitialPlatform;
        SelectedGenre = null;
        LikesStoryGames = false;
        LikesPlayingWithFriends = false;
        ReceiveRecommendations = false;
        FavoriteGames = string.Empty;
        HoursPerWeek = InitialHours;
        LastSessionDate = DateTime.Today;
        ResultText = InitialResultText;
        IsResultVisible = false;
    }

    private string GetPreferences()
    {
        var preferences = new List<string>();

        if (LikesStoryGames)
        {
            preferences.Add("интересный сюжет");
        }

        if (LikesPlayingWithFriends)
        {
            preferences.Add("игра с друзьями");
        }

        return preferences.Count == 0 ? "Не указано" : string.Join(", ", preferences);
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
