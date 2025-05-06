using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SankarnarayanaTraders.Mobile.Services;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace SankarnarayanaTraders.Mobile.Pages
{
    public partial class InventoryPage : ContentPage
    {
        private readonly InventoryViewModel _viewModel;

        public InventoryPage()
        {
            InitializeComponent();
            _viewModel = new InventoryViewModel();
            BindingContext = _viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }

        private async void OnFilterCategoryChanged(object sender, EventArgs e)
        {
            await _viewModel.FilterItemsAsync();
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

    public partial class InventoryViewModel : ObservableObject
    {
        private readonly InventoryService _service;
        private ObservableCollection<ItemDto> _items;
        private ObservableCollection<CategoryDto> _categories;
        private CategoryDto? _selectedCategory;
        private CategoryDto? _filterCategory;
        private string _itemName = string.Empty;
        private decimal _itemPrice;
        private int _itemQuantity;
        private string _newCategoryName = string.Empty;
        private string _addCategoryErrorMessage = string.Empty;
        private bool _isAddCategoryErrorVisible;
        private string _addItemErrorMessage = string.Empty;
        private bool _isAddItemErrorVisible;
        private int _totalItems;
        private decimal _totalStockValue;
        private bool _isEditItemVisible;
        private int _editItemId;
        private string _editItemName = string.Empty;
        private decimal _editItemPrice;
        private int _editItemQuantity;
        private string _editItemErrorMessage = string.Empty;
        private bool _isEditItemErrorVisible;
        private string _errorMessage = string.Empty;
        private bool _isErrorVisible;

        public ObservableCollection<ItemDto> Items
        {
            get => _items;
            set => SetProperty(ref _items, value);
        }

        public ObservableCollection<CategoryDto> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        public CategoryDto? SelectedCategory
        {
            get => _selectedCategory;
            set => SetProperty(ref _selectedCategory, value);
        }

        public CategoryDto? FilterCategory
        {
            get => _filterCategory;
            set => SetProperty(ref _filterCategory, value);
        }

        public string ItemName
        {
            get => _itemName;
            set => SetProperty(ref _itemName, value);
        }

        public decimal ItemPrice
        {
            get => _itemPrice;
            set => SetProperty(ref _itemPrice, value);
        }

        public int ItemQuantity
        {
            get => _itemQuantity;
            set => SetProperty(ref _itemQuantity, value);
        }

        public string NewCategoryName
        {
            get => _newCategoryName;
            set => SetProperty(ref _newCategoryName, value);
        }

        public string AddCategoryErrorMessage
        {
            get => _addCategoryErrorMessage;
            set => SetProperty(ref _addCategoryErrorMessage, value);
        }

        public bool IsAddCategoryErrorVisible
        {
            get => _isAddCategoryErrorVisible;
            set => SetProperty(ref _isAddCategoryErrorVisible, value);
        }

        public string AddItemErrorMessage
        {
            get => _addItemErrorMessage;
            set => SetProperty(ref _addItemErrorMessage, value);
        }

        public bool IsAddItemErrorVisible
        {
            get => _isAddItemErrorVisible;
            set => SetProperty(ref _isAddItemErrorVisible, value);
        }

        public int TotalItems
        {
            get => _totalItems;
            set => SetProperty(ref _totalItems, value);
        }

        public decimal TotalStockValue
        {
            get => _totalStockValue;
            set => SetProperty(ref _totalStockValue, value);
        }

        public bool IsEditItemVisible
        {
            get => _isEditItemVisible;
            set => SetProperty(ref _isEditItemVisible, value);
        }

        public string EditItemName
        {
            get => _editItemName;
            set => SetProperty(ref _editItemName, value);
        }

        public decimal EditItemPrice
        {
            get => _editItemPrice;
            set => SetProperty(ref _editItemPrice, value);
        }

        public int EditItemQuantity
        {
            get => _editItemQuantity;
            set => SetProperty(ref _editItemQuantity, value);
        }

        public string EditItemErrorMessage
        {
            get => _editItemErrorMessage;
            set => SetProperty(ref _editItemErrorMessage, value);
        }

        public bool IsEditItemErrorVisible
        {
            get => _isEditItemErrorVisible;
            set => SetProperty(ref _isEditItemErrorVisible, value);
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

        public IAsyncRelayCommand AddCategoryCommand { get; }
        public IAsyncRelayCommand AddItemCommand { get; }
        public IAsyncRelayCommand FilterItemsCommand { get; }
        public IRelayCommand<ItemDto?> EditItemCommand { get; }
        public IAsyncRelayCommand UpdateItemCommand { get; }
        public IRelayCommand CancelEditCommand { get; }
        public IAsyncRelayCommand<int> DeleteItemCommand { get; }
        public IAsyncRelayCommand LogoutCommand { get; }
        public IAsyncRelayCommand GoBackCommand { get; }

        public InventoryViewModel()
        {
            _service = new InventoryService();
            _items = new ObservableCollection<ItemDto>();
            _categories = new ObservableCollection<CategoryDto>();
            AddCategoryCommand = new AsyncRelayCommand(AddCategoryAsync);
            AddItemCommand = new AsyncRelayCommand(AddItemAsync);
            FilterItemsCommand = new AsyncRelayCommand(FilterItemsAsync);
            EditItemCommand = new RelayCommand<ItemDto?>(EditItem);
            UpdateItemCommand = new AsyncRelayCommand(UpdateItemAsync);
            CancelEditCommand = new RelayCommand(CancelEdit);
            DeleteItemCommand = new AsyncRelayCommand<int>(DeleteItemAsync);
            LogoutCommand = new AsyncRelayCommand(LogoutAsync);
            GoBackCommand = new AsyncRelayCommand(GoBackAsync);
        }

        public async Task InitializeAsync()
        {
            try
            {
                // Load categories
                var (categorySuccess, categories, categoryError) = await _service.GetCategoriesAsync();
                if (categorySuccess)
                {
                    Categories.Clear();
                    Categories.Add(new CategoryDto { Id = 0, Name = "All Categories" });
                    foreach (var category in categories)
                    {
                        Categories.Add(category);
                    }
                    SelectedCategory = Categories.FirstOrDefault(c => c.Id != 0);
                    FilterCategory = Categories.First();
                }
                else
                {
                    ErrorMessage = categoryError ?? "Failed to load categories.";
                    IsErrorVisible = true;
                    if (categoryError?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                        return;
                    }
                }

                // Load items
                await LoadItemsAsync(null);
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

        private async Task AddCategoryAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NewCategoryName))
                {
                    AddCategoryErrorMessage = "Category name is required.";
                    IsAddCategoryErrorVisible = true;
                    return;
                }

                var (success, category, error) = await _service.CreateCategoryAsync(NewCategoryName);
                if (success && category != null)
                {
                    Categories.Add(category);
                    IsAddCategoryErrorVisible = false;
                    NewCategoryName = string.Empty;
                    await Shell.Current.DisplayAlert("Success", "Category added successfully.", "OK");
                }
                else
                {
                    AddCategoryErrorMessage = error ?? "Failed to add category.";
                    IsAddCategoryErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                AddCategoryErrorMessage = "Session expired. Please log in again.";
                IsAddCategoryErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                AddCategoryErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsAddCategoryErrorVisible = true;
            }
        }

        private async Task AddItemAsync()
        {
            try
            {
                if (SelectedCategory == null || SelectedCategory.Id == 0)
                {
                    AddItemErrorMessage = "Please select a category.";
                    IsAddItemErrorVisible = true;
                    return;
                }

                if (string.IsNullOrWhiteSpace(ItemName))
                {
                    AddItemErrorMessage = "Item name is required.";
                    IsAddItemErrorVisible = true;
                    return;
                }

                if (ItemPrice < 0 || ItemQuantity < 0)
                {
                    AddItemErrorMessage = "Price and quantity must be non-negative.";
                    IsAddItemErrorVisible = true;
                    return;
                }

                var (success, item, error) = await _service.CreateItemAsync(SelectedCategory.Id, ItemName, ItemPrice, ItemQuantity);
                if (success && item != null)
                {
                    if (FilterCategory == null || FilterCategory.Id == 0 || FilterCategory.Id == item.CategoryId)
                    {
                        Items.Add(item);
                    }
                    UpdateSummary();
                    IsAddItemErrorVisible = false;
                    ItemName = string.Empty;
                    ItemPrice = 0;
                    ItemQuantity = 0;
                    await Shell.Current.DisplayAlert("Success", "Item added successfully.", "OK");
                }
                else
                {
                    AddItemErrorMessage = error ?? "Failed to add item.";
                    IsAddItemErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                AddItemErrorMessage = "Session expired. Please log in again.";
                IsAddItemErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                AddItemErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsAddItemErrorVisible = true;
            }
        }

        public async Task FilterItemsAsync()
        {
            await LoadItemsAsync(FilterCategory?.Id == 0 ? null : FilterCategory?.Id);
        }

        private async Task LoadItemsAsync(int? categoryId)
        {
            try
            {
                var (success, items, error) = await _service.GetItemsAsync(categoryId);
                if (success)
                {
                    Items.Clear();
                    foreach (var item in items)
                    {
                        Items.Add(item);
                    }
                    UpdateSummary();
                }
                else
                {
                    ErrorMessage = error ?? "Failed to load items.";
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

        private void EditItem(ItemDto? item)
        {
            if (item == null) return;

            _editItemId = item.Id;
            EditItemName = item.ItemName ?? string.Empty;
            EditItemPrice = item.Price;
            EditItemQuantity = item.QuantityInStock;
            IsEditItemVisible = true;
            IsEditItemErrorVisible = false;
        }

        private async Task UpdateItemAsync()
        {
            try
            {
                if (EditItemPrice < 0 || EditItemQuantity < 0)
                {
                    EditItemErrorMessage = "Price and quantity must be non-negative.";
                    IsEditItemErrorVisible = true;
                    return;
                }

                var (success, error) = await _service.UpdateItemAsync(_editItemId, EditItemPrice, EditItemQuantity);
                if (success)
                {
                    var item = Items.FirstOrDefault(i => i.Id == _editItemId);
                    if (item != null)
                    {
                        item.Price = EditItemPrice;
                        item.QuantityInStock = EditItemQuantity;
                    }
                    UpdateSummary();
                    IsEditItemVisible = false;
                    IsEditItemErrorVisible = false;
                    await Shell.Current.DisplayAlert("Success", "Item updated successfully.", "OK");
                }
                else
                {
                    EditItemErrorMessage = error ?? "Failed to update item.";
                    IsEditItemErrorVisible = true;
                    if (error?.Contains("Unauthorized") == true)
                    {
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
            }
            catch (InvalidOperationException ex) when (ex.Message.Contains("Authentication token is missing"))
            {
                EditItemErrorMessage = "Session expired. Please log in again.";
                IsEditItemErrorVisible = true;
                await Shell.Current.GoToAsync("//LoginPage");
            }
            catch (Exception ex)
            {
                EditItemErrorMessage = $"An unexpected error occurred: {ex.Message}";
                IsEditItemErrorVisible = true;
            }
        }

        private void CancelEdit()
        {
            IsEditItemVisible = false;
            IsEditItemErrorVisible = false;
        }

        private async Task DeleteItemAsync(int itemId)
        {
            try
            {
                var confirm = await Shell.Current.DisplayAlert("Confirm Delete", "Are you sure you want to delete this item?", "Yes", "No");
                if (!confirm) return;

                var (success, error) = await _service.DeleteItemAsync(itemId);
                if (success)
                {
                    var item = Items.FirstOrDefault(i => i.Id == itemId);
                    if (item != null)
                    {
                        Items.Remove(item);
                    }
                    UpdateSummary();
                    await Shell.Current.DisplayAlert("Success", "Item deleted successfully.", "OK");
                }
                else
                {
                    ErrorMessage = error ?? "Failed to delete item.";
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

        private void UpdateSummary()
        {
            TotalItems = Items.Count;
            TotalStockValue = Items.Sum(i => i.Price * i.QuantityInStock);
        }

        private async Task LogoutAsync()
        {
            Preferences.Remove("auth_token");
            await Shell.Current.GoToAsync("//LoginPage");
        }

        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("//OwnerDashboardPage");
        }
    }
}