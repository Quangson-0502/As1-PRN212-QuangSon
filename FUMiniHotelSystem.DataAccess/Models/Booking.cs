using System;

namespace FUMiniHotelSystem.DataAccess.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int CustomerID { get; set; }
        public int RoomID { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int BookingStatus { get; set; } // 1 Active, 2 Cancelled
        public DateTime CreatedDate { get; set; }
    }
}
