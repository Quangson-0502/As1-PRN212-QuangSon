using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface IInventoryService
    {
        List<InventoryItem> GetAllItems();
        InventoryItem GetItemById(int id);
        bool AddItem(InventoryItem item);
        bool UpdateItem(InventoryItem item);
        bool DeleteItem(int id);
        List<InventoryItem> SearchItems(string searchTerm);
        List<InventoryItem> GetItemsByCategory(string category);
        List<InventoryItem> GetLowStockItems();
        bool ValidateItem(InventoryItem item);
    }
}
