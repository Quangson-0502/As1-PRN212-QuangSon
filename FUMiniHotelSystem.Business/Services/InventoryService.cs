using System;
using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IInventoryRepository _inventoryRepository;

        public InventoryService(IInventoryRepository inventoryRepository)
        {
            _inventoryRepository = inventoryRepository;
        }

        public List<InventoryItem> GetAllItems()
        {
            return _inventoryRepository.GetAllItems();
        }

        public InventoryItem GetItemById(int id)
        {
            return _inventoryRepository.GetItemById(id);
        }

        public bool AddItem(InventoryItem item)
        {
            if (!ValidateItem(item))
                return false;

            try
            {
                _inventoryRepository.AddItem(item);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateItem(InventoryItem item)
        {
            if (!ValidateItem(item))
                return false;

            try
            {
                _inventoryRepository.UpdateItem(item);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteItem(int id)
        {
            try
            {
                _inventoryRepository.DeleteItem(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<InventoryItem> SearchItems(string searchTerm)
        {
            return _inventoryRepository.SearchItems(searchTerm);
        }

        public List<InventoryItem> GetItemsByCategory(string category)
        {
            return _inventoryRepository.GetItemsByCategory(category);
        }

        public List<InventoryItem> GetLowStockItems()
        {
            return _inventoryRepository.GetLowStockItems();
        }

        public bool ValidateItem(InventoryItem item)
        {
            if (item == null)
                return false;

            if (string.IsNullOrWhiteSpace(item.ItemName) || item.ItemName.Length > 100)
                return false;

            if (string.IsNullOrWhiteSpace(item.Category) || item.Category.Length > 50)
                return false;

            if (item.Quantity < 0)
                return false;

            if (item.MinQuantity < 0)
                return false;

            if (item.UnitPrice < 0)
                return false;

            return true;
        }
    }
}
