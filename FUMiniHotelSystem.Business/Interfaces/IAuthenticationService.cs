using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface IAuthenticationService
    {
        Customer Authenticate(string email, string password);
        bool IsAdmin(Customer customer);
        bool IsCustomer(Customer customer);
        bool ChangePassword(int customerId, string oldPassword, string newPassword);
    }
}
