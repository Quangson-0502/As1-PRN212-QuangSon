using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.DataAccess.Interfaces
{
    public interface IInventoryRepository
    {
        List<InventoryItem> GetAllItems();
        InventoryItem GetItemById(int id);
        void AddItem(InventoryItem item);
        void UpdateItem(InventoryItem item);
        void DeleteItem(int id);
        List<InventoryItem> SearchItems(string searchTerm);
        List<InventoryItem> GetItemsByCategory(string category);
        List<InventoryItem> GetLowStockItems();
    }
}
