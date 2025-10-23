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
    public class CustomerBookingsViewModel : BaseViewModel
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly Customer _currentCustomer;

        private List<BookingDisplayModel> _bookings;
        private BookingDisplayModel _selectedBooking;
        private string _searchText;
        private List<BookingDisplayModel> _filteredBookings;

        public CustomerBookingsViewModel(IBookingService bookingService, IRoomService roomService, Customer currentCustomer)
        {
            _bookingService = bookingService;
            _roomService = roomService;
            _currentCustomer = currentCustomer;
            
            LoadBookings();
            
            SearchCommand = new RelayCommand(SearchBookings);
            RefreshCommand = new RelayCommand(LoadBookings);
            CancelBookingCommand = new RelayCommand(CancelBooking, CanCancelBooking);
        }

        public List<BookingDisplayModel> Bookings
        {
            get => _bookings;
            set
            {
                _bookings = value;
                OnPropertyChanged();
            }
        }

        public List<BookingDisplayModel> FilteredBookings
        {
            get => _filteredBookings;
            set
            {
                _filteredBookings = value;
                OnPropertyChanged();
            }
        }

        public BookingDisplayModel SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                _selectedBooking = value;
                OnPropertyChanged();
                ((RelayCommand)CancelBookingCommand).RaiseCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
            }
        }

        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand CancelBookingCommand { get; }

        private void LoadBookings()
        {
            try
            {
                var customerBookings = _bookingService.GetBookingsByCustomerId(_currentCustomer.CustomerID);
                var rooms = _roomService.GetAllRooms();
                
                Bookings = customerBookings.Select(booking =>
                {
                    var room = rooms.FirstOrDefault(r => r.RoomID == booking.RoomID);
                    return new BookingDisplayModel
                    {
                        BookingID = booking.BookingID,
                        RoomNumber = room?.RoomNumber ?? "Unknown",
                        RoomDescription = room?.RoomDescription ?? "Unknown",
                        CheckInDate = booking.CheckInDate,
                        CheckOutDate = booking.CheckOutDate,
                        TotalAmount = booking.TotalAmount,
                        BookingStatus = booking.BookingStatus,
                        CreatedDate = booking.CreatedDate,
                        StatusText = booking.BookingStatus == 1 ? "Active" : "Cancelled"
                    };
                }).OrderByDescending(b => b.CreatedDate).ToList();

                FilteredBookings = Bookings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading bookings: {ex.Message}");
            }
        }

        private void SearchBookings()
        {
            if (string.IsNullOrEmpty(SearchText))
            {
                FilteredBookings = Bookings;
            }
            else
            {
                FilteredBookings = Bookings.Where(b => 
                    b.RoomNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    b.RoomDescription.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    b.StatusText.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }
        }

        private void CancelBooking()
        {
            if (SelectedBooking != null && SelectedBooking.BookingStatus == 1)
            {
                // This will be handled by the UI to show confirmation dialog
                // The actual implementation will be in the code-behind or a dialog service
            }
        }

        private bool CanCancelBooking()
        {
            return SelectedBooking != null && SelectedBooking.BookingStatus == 1;
        }

    }

    public class BookingDisplayModel
    {
        public int BookingID { get; set; }
        public string RoomNumber { get; set; }
        public string RoomDescription { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public decimal TotalAmount { get; set; }
        public int BookingStatus { get; set; }
        public DateTime CreatedDate { get; set; }
        public string StatusText { get; set; }
    }
}
