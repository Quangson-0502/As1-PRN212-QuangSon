using System;
using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Services;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly JsonDataService _dataService;

        public CategoryRepository()
        {
            _dataService = JsonDataService.Instance;
        }

        public List<string> GetAllCategories()
        {
            return _dataService.Categories.ToList();
        }

        public void AddCategory(string category)
        {
            if (!string.IsNullOrWhiteSpace(category) && !_dataService.Categories.Contains(category))
            {
                _dataService.Categories.Add(category);
                _dataService.SaveData();
            }
        }

        public void DeleteCategory(string category)
        {
            if (_dataService.Categories.Contains(category))
            {
                _dataService.Categories.Remove(category);
                _dataService.SaveData();
            }
        }
    }
}
