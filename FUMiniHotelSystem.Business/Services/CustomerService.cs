using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAllCustomers();
        }

        public Customer GetCustomerById(int id)
        {
            return _customerRepository.GetCustomerById(id);
        }

        public Customer GetCustomerByEmail(string email)
        {
            return _customerRepository.GetCustomerByEmail(email);
        }

        public bool AddCustomer(Customer customer)
        {
            if (!ValidateCustomer(customer))
                return false;

            try
            {
                _customerRepository.AddCustomer(customer);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateCustomer(Customer customer)
        {
            if (!ValidateCustomer(customer))
                return false;

            try
            {
                _customerRepository.UpdateCustomer(customer);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteCustomer(int id)
        {
            try
            {
                _customerRepository.DeleteCustomer(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Customer> SearchCustomers(string searchTerm)
        {
            return _customerRepository.SearchCustomers(searchTerm);
        }

        public bool ValidateCustomer(Customer customer)
        {
            if (customer == null)
                return false;

            if (string.IsNullOrWhiteSpace(customer.CustomerFullName) || customer.CustomerFullName.Length > 50)
                return false;

            if (string.IsNullOrWhiteSpace(customer.Telephone) || customer.Telephone.Length > 12)
                return false;

            if (string.IsNullOrWhiteSpace(customer.EmailAddress) || customer.EmailAddress.Length > 50)
                return false;

            if (!IsValidEmail(customer.EmailAddress))
                return false;

            if (string.IsNullOrWhiteSpace(customer.Password) || customer.Password.Length > 50)
                return false;

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var regex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return regex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }
    }
}
