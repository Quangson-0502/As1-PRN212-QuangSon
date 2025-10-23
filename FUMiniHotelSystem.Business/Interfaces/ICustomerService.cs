using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        Customer GetCustomerById(int id);
        Customer GetCustomerByEmail(string email);
        bool AddCustomer(Customer customer);
        bool UpdateCustomer(Customer customer);
        bool DeleteCustomer(int id);
        List<Customer> SearchCustomers(string searchTerm);
        bool ValidateCustomer(Customer customer);
    }
}
