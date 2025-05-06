using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SankarnarayanaTraders.Mobile.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SankarnarayanaTraders.Mobile.Pages
{
    public partial class OwnerDashboardPage : ContentPage
    {
        private readonly OwnerDashboardViewModel _viewModel;

        public OwnerDashboardPage()
        {
            InitializeComponent();
            _viewModel = new OwnerDashboardViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }
    }

    public partial class OwnerDashboardViewModel : ObservableObject
    {
        private readonly AgentService _agentService;
        private string _agentUserName = string.Empty;
        private string _agentName = string.Empty;
        private string _agentPhone = string.Empty;
        private string? _agentEmail;
        private string _agentInitialPassword = string.Empty;
        private string _addAgentErrorMessage = string.Empty;
        private bool _isAddAgentErrorVisible;
        private ObservableCollection<AgentDto> _agents;
        private bool _isResetPasswordVisible;
        private string _newPassword = string.Empty;
        private string _resetPasswordErrorMessage = string.Empty;
        private bool _isResetPasswordErrorVisible;
        private int _selectedAgentId;
        private int _totalAgents;
        private string _lastAgentAdded = "None";

        public string AgentUserName
        {
            get => _agentUserName;
            set => SetProperty(ref _agentUserName, value);
        }

        public string AgentName
        {
            get => _agentName;
            set => SetProperty(ref _agentName, value);
        }

        public string AgentPhone
        {
            get => _agentPhone;
            set => SetProperty(ref _agentPhone, value);
        }

        public string? AgentEmail
        {
            get => _agentEmail;
            set => SetProperty(ref _agentEmail, value);
        }

        public string AgentInitialPassword
        {
            get => _agentInitialPassword;
            set => SetProperty(ref _agentInitialPassword, value);
        }

        public string AddAgentErrorMessage
        {
            get => _addAgentErrorMessage;
            set => SetProperty(ref _addAgentErrorMessage, value);
        }

        public bool IsAddAgentErrorVisible
        {
            get => _isAddAgentErrorVisible;
            set => SetProperty(ref _isAddAgentErrorVisible, value);
        }

        public ObservableCollection<AgentDto> Agents
        {
            get => _agents;
            set => SetProperty(ref _agents, value);
        }

        public bool IsResetPasswordVisible
        {
            get => _isResetPasswordVisible;
            set => SetProperty(ref _isResetPasswordVisible, value);
        }

        public string NewPassword
        {
            get => _newPassword;
            set => SetProperty(ref _newPassword, value);
        }

        public string ResetPasswordErrorMessage
        {
            get => _resetPasswordErrorMessage;
            set => SetProperty(ref _resetPasswordErrorMessage, value);
        }

        public bool IsResetPasswordErrorVisible
        {
            get => _isResetPasswordErrorVisible;
            set => SetProperty(ref _isResetPasswordErrorVisible, value);
        }

        public int TotalAgents
        {
            get => _totalAgents;
            set => SetProperty(ref _totalAgents, value);
        }

        public string LastAgentAdded
        {
            get => _lastAgentAdded;
            set => SetProperty(ref _lastAgentAdded, value);
        }

        public IAsyncRelayCommand AddAgentCommand { get; }
        public IRelayCommand ResetAgentPasswordCommand { get; }
        public IAsyncRelayCommand SubmitResetPasswordCommand { get; }
        public IRelayCommand CancelResetPasswordCommand { get; }
        public IAsyncRelayCommand LogoutCommand { get; }
        public IAsyncRelayCommand NavigateToInventoryCommand { get; }

        public OwnerDashboardViewModel()
        {
            _agentService = new AgentService();
            _agents = new ObservableCollection<AgentDto>();
            AddAgentCommand = new AsyncRelayCommand(AddAgentAsync);
            ResetAgentPasswordCommand = new RelayCommand<int>(ResetAgentPassword);
            SubmitResetPasswordCommand = new AsyncRelayCommand(SubmitResetPasswordAsync);
            CancelResetPasswordCommand = new RelayCommand(CancelResetPassword);
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);
            NavigateToInventoryCommand = new AsyncRelayCommand(NavigateToInventoryAsync);
        }

        public async Task InitializeAsync()
        {
            try
            {
                await LoadAgentsAsync();
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                AddAgentErrorMessage = "Session expired. Please log in again.";
                IsAddAgentErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }

        private async Task AddAgentAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AgentUserName) || string.IsNullOrWhiteSpace(AgentName) || string.IsNullOrWhiteSpace(AgentPhone) || string.IsNullOrWhiteSpace(AgentInitialPassword))
                {
                    AddAgentErrorMessage = "Username, name, phone, and password are required.";
                    IsAddAgentErrorVisible = true;
                    return;
                }

                var (success, agent, error) = await _agentService.CreateAgentAsync(AgentUserName, AgentName, AgentPhone, AgentEmail, AgentInitialPassword);
                if (success && agent != null)
                {
                    Agents.Add(agent);
                    TotalAgents = Agents.Count;
                    LastAgentAdded = $"Agent {agent.Name} added on {DateTime.Now:MMM dd, yyyy}";
                    IsAddAgentErrorVisible = false;
                    AgentUserName = string.Empty;
                    AgentName = string.Empty;
                    AgentPhone = string.Empty;
                    AgentEmail = null;
                    AgentInitialPassword = string.Empty;
                    await Shell.Current.DisplayAlert("Success", "Agent added successfully.", "OK");
                }
                else
                {
                    AddAgentErrorMessage = error ?? "Failed to add agent.";
                    IsAddAgentErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                AddAgentErrorMessage = "Session expired. Please log in again.";
                IsAddAgentErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                AddAgentErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsAddAgentErrorVisible = true;
            }
        }

        private async Task LoadAgentsAsync()
        {
            try
            {
                var (success, agents, error) = await _agentService.GetAgentsAsync();
                if (success)
                {
                    Agents.Clear();
                    foreach (var agent in agents)
                    {
                        Agents.Add(agent);
                    }
                    TotalAgents = Agents.Count;
                    LastAgentAdded = Agents.Any() ? $"Last agent added on {DateTime.Now:MMM dd, yyyy}" : "None";
                }
                else
                {
                    AddAgentErrorMessage = error ?? "Failed to load agents.";
                    IsAddAgentErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                AddAgentErrorMessage = "Session expired. Please log in again.";
                IsAddAgentErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                AddAgentErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsAddAgentErrorVisible = true;
            }
        }

        private void ResetAgentPassword(int agentId)
        {
            _selectedAgentId = agentId;
            IsResetPasswordVisible = true;
            NewPassword = string.Empty;
            IsResetPasswordErrorVisible = false;
        }

        private async Task SubmitResetPasswordAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewPassword))
                {
                    ResetPasswordErrorMessage = "New password cannot be empty.";
                    IsResetPasswordErrorVisible = true;
                    return;
                }

                var (success, error) = await _agentService.ResetAgentPasswordAsync(_selectedAgentId, NewPassword);
                if (success)
                {
                    IsResetPasswordVisible = false;
                    IsResetPasswordErrorVisible = false;
                    await Shell.Current.DisplayAlert("Success", "Password reset successfully.", "OK");
                }
                else
                {
                    ResetPasswordErrorMessage = error ?? "Failed to reset password.";
                    IsResetPasswordErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                ResetPasswordErrorMessage = "Session expired. Please log in again.";
                IsResetPasswordErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                ResetPasswordErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsResetPasswordErrorVisible = true;
            }
        }

        private void CancelResetPassword()
        {
            IsResetPasswordVisible = false;
            IsResetPasswordErrorVisible = false;
            NewPassword = string.Empty;
        }

        private async Task LogoutAsync()
        {
            Preferences.Remove("auth_token");
            await Shell.Current.GoToAsync("//LoginPage");
        }

        private async Task NavigateToInventoryAsync()
        {
            await Shell.Current.GoToAsync("//InventoryPage");
        }
    }
}