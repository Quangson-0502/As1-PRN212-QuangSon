using System;
using System.ComponentModel;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class CustomerProfileViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;
        private Customer _customer;

        public CustomerProfileViewModel(Customer customer, ICustomerService customerService)
        {
            _customer = customer ?? throw new ArgumentNullException(nameof(customer));
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            
            SaveProfileCommand = new RelayCommand(SaveProfile, CanSaveProfile);
            ChangePasswordCommand = new RelayCommand(ChangePassword, CanChangePassword);
            CancelCommand = new RelayCommand(Cancel);
        }

        public int CustomerID
        {
            get => _customer.CustomerID;
            set
            {
                _customer.CustomerID = value;
                OnPropertyChanged();
            }
        }

        public string CustomerFullName
        {
            get => _customer?.CustomerFullName ?? string.Empty;
            set
            {
                if (_customer != null)
                {
                    _customer.CustomerFullName = value;
                    OnPropertyChanged();
                }
            }
        }

        public string Telephone
        {
            get => _customer?.Telephone ?? string.Empty;
            set
            {
                if (_customer != null)
                {
                    _customer.Telephone = value;
                    OnPropertyChanged();
                }
            }
        }

        public string EmailAddress
        {
            get => _customer?.EmailAddress ?? string.Empty;
            set
            {
                if (_customer != null)
                {
                    _customer.EmailAddress = value;
                    OnPropertyChanged();
                }
            }
        }

        public DateTime? CustomerBirthday
        {
            get => _customer?.CustomerBirthday;
            set
            {
                if (_customer != null)
                {
                    _customer.CustomerBirthday = value;
                    OnPropertyChanged();
                }
            }
        }

        public string StatusText => _customer?.CustomerStatus == 1 ? "Active" : "Inactive";

        private string _message;
        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        private bool _isMessageVisible;
        public bool IsMessageVisible
        {
            get => _isMessageVisible;
            set => SetProperty(ref _isMessageVisible, value);
        }

        public ICommand SaveProfileCommand { get; }
        public ICommand ChangePasswordCommand { get; }
        public ICommand CancelCommand { get; }

        private void SaveProfile()
        {
            try
            {
                if (_customer != null && _customerService != null)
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

                    _customerService.UpdateCustomer(_customer);
                    ShowMessage("Profile updated successfully!");
                }
                else
                {
                    ShowMessage("Error: Customer data is not available.");
                }
            }
            catch (Exception ex)
            {
                ShowMessage($"Error updating profile: {ex.Message}");
            }
        }

        private bool CanSaveProfile()
        {
            return !string.IsNullOrWhiteSpace(CustomerFullName) &&
                   !string.IsNullOrWhiteSpace(Telephone) &&
                   !string.IsNullOrWhiteSpace(EmailAddress);
        }

        private void ChangePassword()
        {
            // This would need to be implemented with password validation
            ShowMessage("Password change functionality will be implemented here.");
        }

        private bool CanChangePassword()
        {
            return true; // Implement password validation logic
        }

        private void Cancel()
        {
            // Reset to original values
            // This would reload the original customer data
        }

        private void ShowMessage(string message)
        {
            Message = message;
            IsMessageVisible = true;
        }

    }
}