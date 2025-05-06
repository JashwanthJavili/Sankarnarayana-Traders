using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SankarnarayanaTraders.Mobile.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SankarnarayanaTraders.Mobile.Pages
{
    public partial class AgentDashboardPage : ContentPage
    {
        private readonly AgentDashboardViewModel _viewModel;

        public AgentDashboardPage()
        {
            InitializeComponent();
            _viewModel = new AgentDashboardViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }

        private async void OnStatusChanged(object sender, EventArgs e)
        {
            var picker = sender as Picker;
            if (picker?.SelectedItem != null)
            {
                var order = picker.BindingContext as OrderDto;
                if (order != null)
                {
                    order.Status = picker.SelectedItem.ToString();
                    await _viewModel.UpdateOrderStatusAsync(order);
                }
            }
        }
    }

    public partial class AgentDashboardViewModel : ObservableObject
    {
        private readonly AgentDashboardService _service;
        private ObservableCollection<OrderDto> _orders;
        private int _totalOrders;
        private int _pendingOrders;
        private string _errorMessage = string.Empty;
        private bool _isErrorVisible;
        private readonly List<string> _statusOptions = new List<string> { "Pending", "Processing", "Shipped", "Delivered" };

        public ObservableCollection<OrderDto> Orders
        {
            get => _orders;
            set => SetProperty(ref _orders, value);
        }

        public int TotalOrders
        {
            get => _totalOrders;
            set => SetProperty(ref _totalOrders, value);
        }

        public int PendingOrders
        {
            get => _pendingOrders;
            set => SetProperty(ref _pendingOrders, value);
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

        public List<string> StatusOptions => _statusOptions;

        public IAsyncRelayCommand<OrderDto> UpdateOrderStatusCommand { get; }
        public IAsyncRelayCommand LogoutCommand { get; }

        public AgentDashboardViewModel()
        {
            _service = new AgentDashboardService();
            _orders = new ObservableCollection<OrderDto>();
            UpdateOrderStatusCommand = new AsyncRelayCommand<OrderDto>(UpdateOrderStatusAsync);
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);
        }

        public async Task InitializeAsync()
        {
            try
            {
                var (success, orders, error) = await _service.GetOrdersAsync();
                if (success)
                {
                    Orders.Clear();
                    foreach (var order in orders)
                    {
                        Orders.Add(order);
                    }
                    TotalOrders = Orders.Count;
                    PendingOrders = Orders.Count(o => o.Status == "Pending");
                }
                else
                {
                    ErrorMessage = error ?? "Failed to load orders.";
                    IsErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                ErrorMessage = "Session expired. Please log in again.";
                IsErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsErrorVisible = true;
            }
        }

        public async Task UpdateOrderStatusAsync(OrderDto? order)
        {
            if (order == null)
            {
                ErrorMessage = "Cannot update status: Order is null.";
                IsErrorVisible = true;
                return;
            }

            try
            {
                var (success, error) = await _service.UpdateOrderStatusAsync(order.Id, order.Status);
                if (success)
                {
                    PendingOrders = Orders.Count(o => o.Status == "Pending");
                    await Shell.Current.DisplayAlert("Success", "Order status updated.", "OK");
                }
                else
                {
                    ErrorMessage = error ?? "Failed to update order status.";
                    IsErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                ErrorMessage = "Session expired. Please log in again.";
                IsErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsErrorVisible = true;
            }
        }

        private async Task LogoutAsync()
        {
            Preferences.Remove("auth_token");
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}