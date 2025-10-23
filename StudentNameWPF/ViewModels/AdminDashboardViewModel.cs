using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class AdminDashboardViewModel : BaseViewModel
    {
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;
        private readonly IBookingService _bookingService;
        private readonly IInventoryService _inventoryService;

        public AdminDashboardViewModel(ICustomerService customerService, IRoomService roomService,
            IBookingService bookingService, IInventoryService inventoryService)
        {
            _customerService = customerService;
            _roomService = roomService;
            _bookingService = bookingService;
            _inventoryService = inventoryService;

            LoadDashboardData();
        }

        public int TotalCustomers { get; set; }
        public int TotalRooms { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveBookings { get; set; }
        public int AvailableRooms { get; set; }
        public int TotalInventoryItems { get; set; }
        public int LowStockItems { get; set; }
        public List<RecentBookingItem> RecentBookings { get; set; }

        private void LoadDashboardData()
        {
            try
            {
                // Load basic statistics
                var customers = _customerService.GetAllCustomers();
                var rooms = _roomService.GetAllRooms();
                var bookings = _bookingService.GetAllBookings();
                var inventoryItems = _inventoryService.GetAllItems();

                TotalCustomers = customers.Count;
                TotalRooms = rooms.Count;
                TotalBookings = bookings.Count;
                TotalRevenue = bookings.Sum(b => b.TotalAmount);
                ActiveBookings = bookings.Count(b => b.BookingStatus == 1);
                AvailableRooms = rooms.Count(r => r.RoomStatus == 1);
                TotalInventoryItems = inventoryItems.Count;
                LowStockItems = inventoryItems.Count(i => i.Quantity <= i.MinQuantity);

                // Load recent bookings (last 10)
                RecentBookings = bookings
                    .OrderByDescending(b => b.CreatedDate)
                    .Take(10)
                    .Select(booking =>
                    {
                        var customer = customers.FirstOrDefault(c => c.CustomerID == booking.CustomerID);
                        var room = rooms.FirstOrDefault(r => r.RoomID == booking.RoomID);

                        return new RecentBookingItem
                        {
                            BookingID = booking.BookingID,
                            CustomerName = customer?.CustomerFullName ?? "Unknown",
                            RoomNumber = room?.RoomNumber ?? "N/A",
                            CheckInDate = booking.CheckInDate,
                            CheckOutDate = booking.CheckOutDate,
                            TotalAmount = booking.TotalAmount,
                            Status = booking.BookingStatus
                        };
                    })
                    .ToList();

                OnPropertyChanged(nameof(TotalCustomers));
                OnPropertyChanged(nameof(TotalRooms));
                OnPropertyChanged(nameof(TotalBookings));
                OnPropertyChanged(nameof(TotalRevenue));
                OnPropertyChanged(nameof(ActiveBookings));
                OnPropertyChanged(nameof(AvailableRooms));
                OnPropertyChanged(nameof(TotalInventoryItems));
                OnPropertyChanged(nameof(LowStockItems));
                OnPropertyChanged(nameof(RecentBookings));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading dashboard data: {ex.Message}");
            }
        }

        public class RecentBookingItem
        {
            public int BookingID { get; set; }
            public string CustomerName { get; set; }
            public string RoomNumber { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public decimal TotalAmount { get; set; }
            public int Status { get; set; }

            public string StatusText => Status switch
            {
                1 => "Active",
                2 => "Completed",
                0 => "Cancelled",
                _ => "Unknown"
            };
        }
    }
}