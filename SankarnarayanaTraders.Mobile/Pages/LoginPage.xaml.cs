using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SankarnarayanaTraders.Mobile.Services;
using System.Threading.Tasks;

namespace SankarnarayanaTraders.Mobile.Pages
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            BindingContext = new LoginViewModel();
        }
    }

    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _errorMessage = string.Empty;
        private bool _isErrorVisible;

        public string Username
        {
            get => _username;
            set => SetProperty(ref _username, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public bool IsErrorVisible
        {
            get => _isErrorVisible;
            set => SetProperty(ref _isErrorVisible, value);
        }

        public IAsyncRelayCommand LoginCommand { get; }

        public LoginViewModel()
        {
            _authService = new AuthService();
            LoginCommand = new AsyncRelayCommand(LoginAsync);
        }

        private async Task LoginAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "Username and password are required.";
                    IsErrorVisible = true;
                    return;
                }

                var (success, token, role, error) = await _authService.LoginAsync(Username, Password);
                if (success && !string.IsNullOrEmpty(token) && !string.IsNullOrEmpty(role))
                {
                    Preferences.Set("auth_token", token);
                    IsErrorVisible = false;

                    if (role == "ShopOwner")
                    {
                        await Shell.Current.GoToAsync("//OwnerDashboardPage");
                    }
                    else if (role == "Agent")
                    {
                        await Shell.Current.GoToAsync("//AgentDashboardPage");
                    }
                }
                else
                {
                    ErrorMessage = error ?? "Invalid username or password.";
                    IsErrorVisible = true;
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
                IsErrorVisible = true;
            }
        }
    }
}