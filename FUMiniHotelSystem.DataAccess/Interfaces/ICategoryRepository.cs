using System.Collections.Generic;

namespace FUMiniHotelSystem.DataAccess.Interfaces
{
    public interface ICategoryRepository
    {
        List<string> GetAllCategories();
        void AddCategory(string category);
        void DeleteCategory(string category);
    }
}
