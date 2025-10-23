using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class AdminCustomerManagementViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;

        private List<Customer> _customers;
        private string _searchText;
        private List<Customer> _filteredCustomers;

        public AdminCustomerManagementViewModel(ICustomerService customerService)
        {
            _customerService = customerService;
            LoadCustomers();
            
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
                FilteredCustomers = Customers;
                OnPropertyChanged(nameof(TotalCustomers));
                OnPropertyChanged(nameof(ActiveCustomers));
                OnPropertyChanged(nameof(InactiveCustomers));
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

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public int TotalCustomers => Customers?.Count ?? 0;
        public int ActiveCustomers => Customers?.Count(c => c.CustomerStatus == 1) ?? 0;
        public int InactiveCustomers => Customers?.Count(c => c.CustomerStatus == 0) ?? 0;

        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        private void LoadCustomers()
        {
            try
            {
                Customers = _customerService.GetAllCustomers();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading customers: {ex.Message}");
            }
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