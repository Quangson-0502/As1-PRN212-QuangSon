using System;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _email;
        private string _password;
        private string _errorMessage;
        private readonly IAuthenticationService _authService;

        public LoginViewModel()
        {
            ICustomerRepository customerRepository = new CustomerRepository();
            _authService = new AuthenticationService(customerRepository);
            
            LoginCommand = new RelayCommand(Login, CanLogin);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }

        public event EventHandler<Customer> LoginSuccessful;

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrWhiteSpace(Password);
        }

        private void Login()
        {
            try
            {
                ErrorMessage = string.Empty;
                var customer = _authService.Authenticate(Email, Password);
                
                if (customer != null)
                {
                    LoginSuccessful?.Invoke(this, customer);
                }
                else
                {
                    ErrorMessage = "Invalid email or password.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Login failed: {ex.Message}";
            }
        }
    }

}
