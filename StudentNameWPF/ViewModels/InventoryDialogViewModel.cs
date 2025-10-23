using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.ViewModels
{
    public class InventoryDialogViewModel : BaseViewModel
    {
        private readonly IInventoryService _inventoryService;
        private readonly ICategoryService _categoryService;
        private InventoryItem _item;
        private bool _isEditMode;

        public InventoryDialogViewModel(InventoryItem item = null)
        {
            _inventoryService = new InventoryService(new InventoryRepository());
            _categoryService = new CategoryService(new CategoryRepository());
            _isEditMode = item != null;
            _item = item ?? new InventoryItem();
            
            LoadCategories();
            
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            
            DialogTitle = _isEditMode ? "Edit Inventory Item" : "Add New Inventory Item";
        }

        public string DialogTitle { get; set; }
        
        public List<string> Categories { get; set; }
        
        public int ItemID
        {
            get => _item.ItemID;
            set
            {
                _item.ItemID = value;
                OnPropertyChanged(nameof(ItemID));
            }
        }

        public string ItemName
        {
            get => _item.ItemName;
            set
            {
                _item.ItemName = value;
                OnPropertyChanged(nameof(ItemName));
            }
        }

        public string Description
        {
            get => _item.Description;
            set
            {
                _item.Description = value;
                OnPropertyChanged(nameof(Description));
            }
        }

        public string SelectedCategory
        {
            get => _item.Category;
            set
            {
                _item.Category = value;
                OnPropertyChanged(nameof(SelectedCategory));
            }
        }

        public int Quantity
        {
            get => _item.Quantity;
            set
            {
                _item.Quantity = value;
                OnPropertyChanged(nameof(Quantity));
                UpdateStatus();
            }
        }

        public int MinQuantity
        {
            get => _item.MinQuantity;
            set
            {
                _item.MinQuantity = value;
                OnPropertyChanged(nameof(MinQuantity));
                UpdateStatus();
            }
        }

        public decimal UnitPrice
        {
            get => _item.UnitPrice;
            set
            {
                _item.UnitPrice = value;
                OnPropertyChanged(nameof(UnitPrice));
            }
        }

        public string Supplier
        {
            get => _item.Supplier;
            set
            {
                _item.Supplier = value;
                OnPropertyChanged(nameof(Supplier));
            }
        }

        public string Status
        {
            get => _item.Status;
            set
            {
                _item.Status = value;
                OnPropertyChanged(nameof(Status));
            }
        }

        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        private bool _isMessageVisible;
        public bool IsMessageVisible
        {
            get => _isMessageVisible;
            set
            {
                _isMessageVisible = value;
                OnPropertyChanged(nameof(IsMessageVisible));
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadCategories()
        {
            Categories = _categoryService.GetAllCategories().ToList();
        }

        private void UpdateStatus()
        {
            Status = Quantity <= MinQuantity ? "Low Stock" : "In Stock";
        }

        private void Save()
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(ItemName))
                {
                    ShowMessage("Item name is required.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(SelectedCategory))
                {
                    ShowMessage("Please select a category.");
                    return;
                }

                if (Quantity < 0)
                {
                    ShowMessage("Quantity cannot be negative.");
                    return;
                }

                if (MinQuantity < 0)
                {
                    ShowMessage("Minimum quantity cannot be negative.");
                    return;
                }

                if (UnitPrice < 0)
                {
                    ShowMessage("Unit price cannot be negative.");
                    return;
                }

                if (_isEditMode)
                {
                    _inventoryService.UpdateItem(_item);
                    ShowMessage("Inventory item updated successfully!");
                }
                else
                {
                    _inventoryService.AddItem(_item);
                    ShowMessage("Inventory item added successfully!");
                }
                
                DialogResult = true;
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}");
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(ItemName) &&
                   !string.IsNullOrWhiteSpace(SelectedCategory) &&
                   Quantity >= 0 &&
                   MinQuantity >= 0 &&
                   UnitPrice >= 0;
        }

        private void Cancel()
        {
            DialogResult = false;
        }

        private void ShowMessage(string message)
        {
            Message = message;
            IsMessageVisible = true;
        }

        public bool? DialogResult { get; set; }

    }
}