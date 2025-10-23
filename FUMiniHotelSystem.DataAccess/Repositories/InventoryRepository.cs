using System;
using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class InventoryRepository : IInventoryRepository
    {
        private readonly JsonDataService _dataService;

        public InventoryRepository()
        {
            _dataService = JsonDataService.Instance;
        }

        public List<InventoryItem> GetAllItems()
        {
            return _dataService.InventoryItems.ToList();
        }

        public InventoryItem GetItemById(int id)
        {
            return _dataService.InventoryItems.FirstOrDefault(item => item.ItemID == id);
        }

        public void AddItem(InventoryItem item)
        {
            if (item.ItemID == 0)
            {
                item.ItemID = _dataService.InventoryItems.Count > 0 
                    ? _dataService.InventoryItems.Max(i => i.ItemID) + 1 
                    : 1;
            }
            item.LastUpdated = DateTime.Now;
            item.Status = item.Quantity <= item.MinQuantity ? "Low Stock" : "In Stock";
            _dataService.InventoryItems.Add(item);
            _dataService.SaveData();
        }

        public void UpdateItem(InventoryItem item)
        {
            var existingItem = _dataService.InventoryItems.FirstOrDefault(i => i.ItemID == item.ItemID);
            if (existingItem != null)
            {
                var index = _dataService.InventoryItems.IndexOf(existingItem);
                item.LastUpdated = DateTime.Now;
                item.Status = item.Quantity <= item.MinQuantity ? "Low Stock" : "In Stock";
                _dataService.InventoryItems[index] = item;
                _dataService.SaveData();
            }
        }

        public void DeleteItem(int id)
        {
            var item = _dataService.InventoryItems.FirstOrDefault(i => i.ItemID == id);
            if (item != null)
            {
                _dataService.InventoryItems.Remove(item);
                _dataService.SaveData();
            }
        }

        public List<InventoryItem> SearchItems(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllItems();

            return _dataService.InventoryItems.Where(item =>
                item.ItemName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                item.Description.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                item.Category.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                item.Supplier.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public List<InventoryItem> GetItemsByCategory(string category)
        {
            if (string.IsNullOrEmpty(category))
                return GetAllItems();

            return _dataService.InventoryItems.Where(item => item.Category == category).ToList();
        }

        public List<InventoryItem> GetLowStockItems()
        {
            return _dataService.InventoryItems.Where(item => item.Quantity <= item.MinQuantity).ToList();
        }
    }
}
