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

        private async void OnButtonClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            if (button != null)
            {
                await button.ScaleTo(0.95, 100, Easing.CubicIn);
                await button.ScaleTo(1.0, 100, Easing.CubicOut);
            }
        }
    }

    public partial class OwnerDashboardViewModel : ObservableObject
    {
        private readonly AgentService _agentService;
        private ObservableCollection<AgentDto> _agents;
        private int _totalAgents;
        private string _lastAgentAdded = "None";

        public ObservableCollection<AgentDto> Agents
        {
            get => _agents;
            set => SetProperty(ref _agents, value);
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

        public IAsyncRelayCommand NavigateToInventoryCommand { get; }
        public IAsyncRelayCommand NavigateToManageAgentsCommand { get; }
        public IAsyncRelayCommand LogoutCommand { get; }

        public OwnerDashboardViewModel()
        {
            _agentService = new AgentService();
            _agents = new ObservableCollection<AgentDto>();
            NavigateToInventoryCommand = new AsyncRelayCommand(NavigateToInventoryAsync);
            NavigateToManageAgentsCommand = new AsyncRelayCommand(NavigateToManageAgentsAsync);
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);
        }

        public async Task InitializeAsync()
        {
            try
            {
                await LoadAgentsAsync();
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                await Shell.Current.DisplayAlert("Error", "Session expired. Please log in again.", "OK");
                await Shell.Current.GoToAsync("//LoginPage");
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
                    await Shell.Current.DisplayAlert("Error", error ?? "Failed to load agents.", "OK");
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                await Shell.Current.DisplayAlert("Error", "Session expired. Please log in again.", "OK");
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"An unexpected error occurred: {ex.Message}", "OK");
            }
        }

        private async Task NavigateToInventoryAsync()
        {
            await Shell.Current.GoToAsync("//InventoryPage");
        }

        private async Task NavigateToManageAgentsAsync()
        {
            await Shell.Current.GoToAsync("//ManageAgentsPage");
        }

        private async Task LogoutAsync()
        {
            Preferences.Remove("auth_token");
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}