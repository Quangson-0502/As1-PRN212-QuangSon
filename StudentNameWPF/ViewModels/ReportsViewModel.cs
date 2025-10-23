using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class ReportsViewModel : BaseViewModel
    {
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;

        private DateTime _startDate;
        private DateTime _endDate;
        private List<BookingReportModel> _bookingReports;
        private List<RevenueReportModel> _revenueReports;
        private decimal _totalRevenue;
        private int _totalBookings;
        private int _totalCustomers;
        private string _selectedReportType;
        private decimal _averageBookingValue;
        private string _mostPopularRoom;
        private List<Booking> _reportData;

        public ReportsViewModel(IBookingService bookingService, ICustomerService customerService, IRoomService roomService)
        {
            _bookingService = bookingService;
            _customerService = customerService;
            _roomService = roomService;
            
            StartDate = DateTime.Today.AddDays(-30);
            EndDate = DateTime.Today;
            SelectedReportType = "Revenue";
            
            GenerateReportCommand = new RelayCommand(GenerateReport);
            ExportReportCommand = new RelayCommand(ExportReport, CanExportReport);
        }

        public DateTime StartDate
        {
            get => _startDate;
            set
            {
                _startDate = value;
                OnPropertyChanged();
            }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set
            {
                _endDate = value;
                OnPropertyChanged();
            }
        }

        public List<BookingReportModel> BookingReports
        {
            get => _bookingReports;
            set
            {
                _bookingReports = value;
                OnPropertyChanged();
            }
        }

        public List<RevenueReportModel> RevenueReports
        {
            get => _revenueReports;
            set
            {
                _revenueReports = value;
                OnPropertyChanged();
            }
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set
            {
                _totalRevenue = value;
                OnPropertyChanged();
            }
        }

        public int TotalBookings
        {
            get => _totalBookings;
            set
            {
                _totalBookings = value;
                OnPropertyChanged();
            }
        }

        public int TotalCustomers
        {
            get => _totalCustomers;
            set
            {
                _totalCustomers = value;
                OnPropertyChanged();
            }
        }

        public string SelectedReportType
        {
            get => _selectedReportType;
            set
            {
                _selectedReportType = value;
                OnPropertyChanged();
            }
        }

        public List<string> ReportTypes => new List<string> { "Revenue", "Bookings", "Customers" };

        public decimal AverageBookingValue
        {
            get => _averageBookingValue;
            set
            {
                _averageBookingValue = value;
                OnPropertyChanged();
            }
        }

        public string MostPopularRoom
        {
            get => _mostPopularRoom;
            set
            {
                _mostPopularRoom = value;
                OnPropertyChanged();
            }
        }

        public List<Booking> ReportData
        {
            get => _reportData;
            set
            {
                _reportData = value;
                OnPropertyChanged();
            }
        }

        public ICommand GenerateReportCommand { get; }
        public ICommand ExportReportCommand { get; }

        private void GenerateReport()
        {
            try
            {
                // Validate date range
                if (StartDate > EndDate)
                {
                    System.Diagnostics.Debug.WriteLine("Error: Start date cannot be after end date");
                    return;
                }

                var bookings = _bookingService.GetBookingsByDateRange(StartDate, EndDate);
                var customers = _customerService.GetAllCustomers();
                var rooms = _roomService.GetAllRooms();

                // Calculate statistics for the selected date range only
                TotalRevenue = bookings.Sum(b => b.TotalAmount);
                TotalBookings = bookings.Count;
                TotalCustomers = customers.Count(c => 
                    bookings.Any(b => b.CustomerID == c.CustomerID));
                AverageBookingValue = bookings.Count > 0 ? bookings.Average(b => b.TotalAmount) : 0;
                
                // Find most popular room in the date range
                var roomBookings = bookings.GroupBy(b => b.RoomID)
                    .OrderByDescending(g => g.Count())
                    .FirstOrDefault();
                if (roomBookings != null)
                {
                    var room = rooms.FirstOrDefault(r => r.RoomID == roomBookings.Key);
                    MostPopularRoom = room?.RoomNumber ?? "Unknown";
                }
                else
                {
                    MostPopularRoom = "No bookings";
                }
                
                // Sort data in descending order by created date as required
                ReportData = bookings.OrderByDescending(b => b.CreatedDate).ToList();

                switch (SelectedReportType)
                {
                    case "Revenue":
                        GenerateRevenueReport(bookings, rooms);
                        break;
                    case "Bookings":
                        GenerateBookingReport(bookings, customers, rooms);
                        break;
                    case "Customers":
                        GenerateCustomerReport(customers, bookings);
                        break;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error generating report: {ex.Message}");
            }
        }

        private void GenerateRevenueReport(List<Booking> bookings, List<Room> rooms)
        {
            RevenueReports = bookings
                .GroupBy(b => b.CheckInDate.Date)
                .Select(g => new RevenueReportModel
                {
                    Date = g.Key,
                    Revenue = g.Sum(b => b.TotalAmount),
                    BookingCount = g.Count()
                })
                .OrderByDescending(r => r.Date) // Sort in descending order as required
                .ToList();
        }

        private void GenerateBookingReport(List<Booking> bookings, List<Customer> customers, List<Room> rooms)
        {
            BookingReports = bookings
                .Select(booking =>
                {
                    var customer = customers.FirstOrDefault(c => c.CustomerID == booking.CustomerID);
                    var room = rooms.FirstOrDefault(r => r.RoomID == booking.RoomID);
                    return new BookingReportModel
                    {
                        BookingID = booking.BookingID,
                        CustomerName = customer?.CustomerFullName ?? "Unknown",
                        RoomNumber = room?.RoomNumber ?? "Unknown",
                        CheckInDate = booking.CheckInDate,
                        CheckOutDate = booking.CheckOutDate,
                        TotalAmount = booking.TotalAmount,
                        Status = booking.BookingStatus == 1 ? "Active" : "Cancelled"
                    };
                })
                .OrderByDescending(b => b.CheckInDate) // Sort in descending order as required
                .ToList();
        }

        private void GenerateCustomerReport(List<Customer> customers, List<Booking> bookings)
        {
            BookingReports = customers
                .Select(customer =>
                {
                    var customerBookings = bookings.Where(b => b.CustomerID == customer.CustomerID).ToList();
                    return new BookingReportModel
                    {
                        BookingID = 0,
                        CustomerName = customer.CustomerFullName,
                        RoomNumber = "",
                        CheckInDate = DateTime.MinValue,
                        CheckOutDate = DateTime.MinValue,
                        TotalAmount = customerBookings.Sum(b => b.TotalAmount),
                        Status = $"Bookings: {customerBookings.Count}"
                    };
                })
                .OrderByDescending(c => c.TotalAmount) // Sort in descending order as required
                .ToList();
        }

        private void ExportReport()
        {
            // This will be handled by the UI to export the report
        }

        private bool CanExportReport()
        {
            return (BookingReports?.Any() == true) || (RevenueReports?.Any() == true);
        }

    }

    public class BookingReportModel
    {
        public int BookingID { get; set; }
        public string CustomerName { get; set; }
        public string RoomNumber { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; }
    }

    public class RevenueReportModel
    {
        public DateTime Date { get; set; }
        public decimal Revenue { get; set; }
        public int BookingCount { get; set; }
    }
}
