using System;

namespace FUMiniHotelSystem.DataAccess.Models
{
    public class InventoryItem
    {
        public int ItemID { get; set; }
        public string ItemName { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public int MinQuantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string Supplier { get; set; }
        public DateTime LastUpdated { get; set; }
        public string Status { get; set; }
    }
}
