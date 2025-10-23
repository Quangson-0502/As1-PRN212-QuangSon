using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class InventoryViewModel : BaseViewModel
    {
        private readonly IInventoryService _inventoryService;
        private readonly ICategoryService _categoryService;

        private List<InventoryItem> _inventoryItems;
        private List<InventoryItem> _filteredItems;
        private InventoryItem _selectedItem;
        private string _searchText;
        private string _selectedCategory;
        private List<string> _categories;
        private bool _isMessageVisible;
        private string _message;

        public InventoryViewModel(IInventoryService inventoryService, ICategoryService categoryService)
        {
            _inventoryService = inventoryService;
            _categoryService = categoryService;
            
            LoadInventoryItems();
            LoadCategories();
            
            AddItemCommand = new RelayCommand(AddItem);
            EditItemCommand = new RelayCommand(EditItem, CanEditItem);
            DeleteItemCommand = new RelayCommand(DeleteItem, CanDeleteItem);
            SearchCommand = new RelayCommand(SearchItems);
            RefreshCommand = new RelayCommand(LoadInventoryItems);
            FilterCommand = new RelayCommand(FilterItems);
        }

        public List<InventoryItem> InventoryItems
        {
            get => _inventoryItems;
            set
            {
                _inventoryItems = value;
                OnPropertyChanged();
            }
        }

        public List<InventoryItem> FilteredItems
        {
            get => _filteredItems;
            set
            {
                _filteredItems = value;
                OnPropertyChanged();
            }
        }

        public InventoryItem SelectedItem
        {
            get => _selectedItem;
            set
            {
                _selectedItem = value;
                OnPropertyChanged();
                ((RelayCommand)EditItemCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteItemCommand).RaiseCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged();
                FilterItems();
            }
        }

        public List<string> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged();
            }
        }

        public bool IsMessageVisible
        {
            get => _isMessageVisible;
            set
            {
                _isMessageVisible = value;
                OnPropertyChanged();
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddItemCommand { get; }
        public ICommand EditItemCommand { get; }
        public ICommand DeleteItemCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand FilterCommand { get; }

        private void LoadInventoryItems()
        {
            try
            {
                InventoryItems = _inventoryService.GetAllItems();
                FilteredItems = InventoryItems;
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading inventory items: {ex.Message}", true);
            }
        }

        private void LoadCategories()
        {
            try
            {
                Categories = _categoryService.GetAllCategories();
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading categories: {ex.Message}", true);
            }
        }

        private void AddItem()
        {
            var dialog = new Views.Dialogs.InventoryDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadInventoryItems();
            }
        }

        private void EditItem()
        {
            if (SelectedItem != null)
            {
                var dialog = new Views.Dialogs.InventoryDialog(SelectedItem);
                if (dialog.ShowDialog() == true)
                {
                    LoadInventoryItems();
                }
            }
        }

        private bool CanEditItem()
        {
            return SelectedItem != null;
        }

        private void DeleteItem()
        {
            if (SelectedItem != null)
            {
                var confirmationDialog = new Views.Dialogs.ConfirmationDialog(
                    $"Are you sure you want to delete item '{SelectedItem.ItemName}'?\n\nThis action cannot be undone.");
                
                if (confirmationDialog.ShowDialog() == true)
                {
                    try
                    {
                        _inventoryService.DeleteItem(SelectedItem.ItemID);
                        LoadInventoryItems();
                        MessageBox.Show("Inventory item deleted successfully.", "Success", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting item: {ex.Message}", "Error", 
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private bool CanDeleteItem()
        {
            return SelectedItem != null;
        }

        private void SearchItems()
        {
            try
            {
                if (string.IsNullOrEmpty(SearchText))
                {
                    FilteredItems = InventoryItems;
                }
                else
                {
                    FilteredItems = InventoryItems.Where(item =>
                        item.ItemName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        item.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                        item.Category.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                    ).ToList();
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error searching items: {ex.Message}", true);
            }
        }

        private void FilterItems()
        {
            try
            {
                var filtered = InventoryItems;

                if (!string.IsNullOrEmpty(SelectedCategory) && SelectedCategory != "All")
                {
                    filtered = filtered.Where(item => item.Category == SelectedCategory).ToList();
                }

                FilteredItems = filtered;
            }
            catch (Exception ex)
            {
                ShowMessage($"Error filtering items: {ex.Message}", true);
            }
        }

        private void ShowMessage(string message, bool isVisible)
        {
            Message = message;
            IsMessageVisible = isVisible;
            
            // Auto-hide message after 3 seconds
            if (isVisible)
            {
                System.Threading.Tasks.Task.Delay(3000).ContinueWith(_ => 
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        IsMessageVisible = false;
                    });
                });
            }
        }
    }
}