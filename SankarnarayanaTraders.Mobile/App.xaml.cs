namespace SankarnarayanaTraders.Mobile
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }

        protected override async void OnStart()
        {
            base.OnStart();
            var authService = new Services.AuthService();
            var (isValid, role, error) = await authService.ValidateTokenAsync();
            if (isValid && !string.IsNullOrEmpty(role))
            {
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
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}