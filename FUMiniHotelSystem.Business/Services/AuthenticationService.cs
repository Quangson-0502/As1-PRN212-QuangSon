using System;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly ICustomerRepository _customerRepository;

        public AuthenticationService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Customer Authenticate(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                System.Diagnostics.Debug.WriteLine("Authentication failed: Empty email or password");
                return null;
            }

            var customer = _customerRepository.GetCustomerByEmail(email);
            if (customer == null)
            {
                System.Diagnostics.Debug.WriteLine($"Authentication failed: Customer not found for email {email}");
                return null;
            }
            
            if (customer.CustomerStatus != 1)
            {
                System.Diagnostics.Debug.WriteLine($"Authentication failed: Customer status is {customer.CustomerStatus}");
                return null;
            }

            if (customer.Password == password)
            {
                System.Diagnostics.Debug.WriteLine($"Authentication successful for {email}");
                return customer;
            }

            System.Diagnostics.Debug.WriteLine($"Authentication failed: Password mismatch for {email}");
            return null;
        }

        public bool IsAdmin(Customer customer)
        {
            if (customer == null)
                return false;

            // Check if customer is admin by email address
            return customer.EmailAddress == "admin@FUMiniHotelSystem.com";
        }

        public bool IsCustomer(Customer customer)
        {
            if (customer == null)
                return false;

            // Check if customer is not admin (regular customer)
            return customer.EmailAddress != "admin@FUMiniHotelSystem.com";
        }

        public bool ChangePassword(int customerId, string oldPassword, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length > 50)
                return false;

            var customer = _customerRepository.GetCustomerById(customerId);
            if (customer == null || customer.CustomerStatus != 1)
                return false;

            if (customer.Password != oldPassword)
                return false;

            try
            {
                customer.Password = newPassword;
                _customerRepository.UpdateCustomer(customer);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
