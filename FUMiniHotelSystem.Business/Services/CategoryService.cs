using System;
using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;

namespace FUMiniHotelSystem.Business.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public List<string> GetAllCategories()
        {
            return _categoryRepository.GetAllCategories();
        }

        public bool AddCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category) || category.Length > 50)
                return false;

            try
            {
                _categoryRepository.AddCategory(category);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteCategory(string category)
        {
            try
            {
                _categoryRepository.DeleteCategory(category);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
