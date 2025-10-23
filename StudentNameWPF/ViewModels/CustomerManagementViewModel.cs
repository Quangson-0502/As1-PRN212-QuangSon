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
    public class CustomerManagementViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;

        private List<Customer> _customers;
        private Customer _selectedCustomer;
        private string _searchText;
        private List<Customer> _filteredCustomers;

        public CustomerManagementViewModel(ICustomerService customerService)
        {
            _customerService = customerService;
            LoadCustomers();
            
            AddCustomerCommand = new RelayCommand(AddCustomer);
            EditCustomerCommand = new RelayCommand(EditCustomer, CanEditCustomer);
            DeleteCustomerCommand = new RelayCommand(DeleteCustomer, CanDeleteCustomer);
            SearchCommand = new RelayCommand(SearchCustomers);
            RefreshCommand = new RelayCommand(LoadCustomers);
        }

        public List<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value;
                OnPropertyChanged();
            }
        }

        public List<Customer> FilteredCustomers
        {
            get => _filteredCustomers;
            set
            {
                _filteredCustomers = value;
                OnPropertyChanged();
            }
        }

        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
                ((RelayCommand)EditCustomerCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCustomerCommand).RaiseCanExecuteChanged();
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

        public ICommand AddCustomerCommand { get; }
        public ICommand EditCustomerCommand { get; }
        public ICommand DeleteCustomerCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        private void LoadCustomers()
        {
            try
            {
                Customers = _customerService.GetAllCustomers();
                FilteredCustomers = Customers;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading customers: {ex.Message}");
            }
        }

        private void AddCustomer()
        {
            var dialog = new Views.Dialogs.CustomerDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadCustomers();
            }
        }

        private void EditCustomer()
        {
            if (SelectedCustomer != null)
            {
                var dialog = new Views.Dialogs.CustomerDialog(SelectedCustomer);
                if (dialog.ShowDialog() == true)
                {
                    LoadCustomers();
                }
            }
        }

        private bool CanEditCustomer()
        {
            return SelectedCustomer != null;
        }

        private void DeleteCustomer()
        {
            if (SelectedCustomer != null)
            {
                // Prevent admin from deleting themselves
                if (SelectedCustomer.EmailAddress == "admin@FUMiniHotelSystem.com")
                {
                    MessageBox.Show("Cannot delete admin account.", "Error", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var confirmationDialog = new Views.Dialogs.ConfirmationDialog(
                    $"Are you sure you want to delete customer '{SelectedCustomer.CustomerFullName}'?\n\nThis action cannot be undone.");
                
                if (confirmationDialog.ShowDialog() == true)
                {
                    try
                    {
                        _customerService.DeleteCustomer(SelectedCustomer.CustomerID);
                        LoadCustomers();
                        MessageBox.Show("Customer deleted successfully.", "Success", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting customer: {ex.Message}", "Error", 
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private bool CanDeleteCustomer()
        {
            return SelectedCustomer != null;
        }

        private void SearchCustomers()
        {
            if (string.IsNullOrEmpty(SearchText))
            {
                FilteredCustomers = Customers;
            }
            else
            {
                FilteredCustomers = _customerService.SearchCustomers(SearchText);
            }
        }
    }
}