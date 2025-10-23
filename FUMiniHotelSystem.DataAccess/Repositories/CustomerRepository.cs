using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly JsonDataService _dataService;

        public CustomerRepository()
        {
            _dataService = JsonDataService.Instance;
        }

        public List<Customer> GetAllCustomers()
        {
            return _dataService.Customers.Where(c => c.CustomerStatus == 1).ToList();
        }

        public Customer GetCustomerById(int id)
        {
            return _dataService.Customers.FirstOrDefault(c => c.CustomerID == id);
        }

        public Customer GetCustomerByEmail(string email)
        {
            return _dataService.Customers.FirstOrDefault(c => c.EmailAddress == email);
        }

        public void AddCustomer(Customer customer)
        {
            if (customer.CustomerID == 0)
            {
                customer.CustomerID = _dataService.Customers.Count > 0 
                    ? _dataService.Customers.Max(c => c.CustomerID) + 1 
                    : 1;
            }
            _dataService.Customers.Add(customer);
            _dataService.SaveData();
        }

        public void UpdateCustomer(Customer customer)
        {
            var existingCustomer = _dataService.Customers.FirstOrDefault(c => c.CustomerID == customer.CustomerID);
            if (existingCustomer != null)
            {
                var index = _dataService.Customers.IndexOf(existingCustomer);
                _dataService.Customers[index] = customer;
                _dataService.SaveData();
            }
        }

        public void DeleteCustomer(int id)
        {
            var customer = _dataService.Customers.FirstOrDefault(c => c.CustomerID == id);
            if (customer != null)
            {
                customer.CustomerStatus = 2; // Mark as deleted
                _dataService.SaveData();
            }
        }

        public List<Customer> SearchCustomers(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllCustomers();

            return _dataService.Customers.Where(c => c.CustomerStatus == 1 && 
                (c.CustomerFullName.Contains(searchTerm) || 
                 c.EmailAddress.Contains(searchTerm) || 
                 c.Telephone.Contains(searchTerm))).ToList();
        }
    }
}
