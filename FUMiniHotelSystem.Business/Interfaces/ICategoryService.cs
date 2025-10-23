using System.Collections.Generic;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface ICategoryService
    {
        List<string> GetAllCategories();
        bool AddCategory(string category);
        bool DeleteCategory(string category);
    }
}
