using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.ViewModels
{
    public class CustomerDialogViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;
        private Customer _customer;
        private bool _isEditMode;

        public CustomerDialogViewModel(Customer customer = null)
        {
            _customerService = new CustomerService(new CustomerRepository());
            _isEditMode = customer != null;
            _customer = customer ?? new Customer();
            
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            
            DialogTitle = _isEditMode ? "Edit Customer" : "Add New Customer";
            
            // Initialize password for new customers
            if (!_isEditMode)
            {
                _customer.Password = "password123"; // Default password for new customers
            }
        }

        public string DialogTitle { get; set; }
        
        public int CustomerID
        {
            get => _customer.CustomerID;
            set
            {
                _customer.CustomerID = value;
                OnPropertyChanged(nameof(CustomerID));
            }
        }

        public string CustomerFullName
        {
            get => _customer.CustomerFullName;
            set
            {
                _customer.CustomerFullName = value;
                OnPropertyChanged(nameof(CustomerFullName));
            }
        }

        public string Telephone
        {
            get => _customer.Telephone;
            set
            {
                _customer.Telephone = value;
                OnPropertyChanged(nameof(Telephone));
            }
        }

        public string EmailAddress
        {
            get => _customer.EmailAddress;
            set
            {
                _customer.EmailAddress = value;
                OnPropertyChanged(nameof(EmailAddress));
            }
        }

        public DateTime? CustomerBirthday
        {
            get => _customer.CustomerBirthday;
            set
            {
                _customer.CustomerBirthday = value ?? DateTime.Now;
                OnPropertyChanged(nameof(CustomerBirthday));
            }
        }

        public int CustomerStatus
        {
            get => _customer.CustomerStatus;
            set
            {
                _customer.CustomerStatus = value;
                OnPropertyChanged(nameof(CustomerStatus));
            }
        }

        public string Password
        {
            get => _customer.Password;
            set
            {
                _customer.Password = value;
                OnPropertyChanged(nameof(Password));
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

        private void Save()
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(CustomerFullName))
                {
                    ShowMessage("Full name is required.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Telephone))
                {
                    ShowMessage("Telephone is required.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(EmailAddress))
                {
                    ShowMessage("Email address is required.");
                    return;
                }

                // Validate email format
                if (!EmailAddress.Contains("@") || !EmailAddress.Contains("."))
                {
                    ShowMessage("Please enter a valid email address.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(Password))
                {
                    ShowMessage("Password is required.");
                    return;
                }

                if (_isEditMode)
                {
                    _customerService.UpdateCustomer(_customer);
                    ShowMessage("Customer updated successfully!");
                }
                else
                {
                    _customerService.AddCustomer(_customer);
                    ShowMessage("Customer added successfully!");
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
            return !string.IsNullOrWhiteSpace(CustomerFullName) &&
                   !string.IsNullOrWhiteSpace(Telephone) &&
                   !string.IsNullOrWhiteSpace(EmailAddress);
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
