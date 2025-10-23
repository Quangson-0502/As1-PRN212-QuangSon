using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class CustomerBookingHistoryViewModel : BaseViewModel
    {
        private readonly IBookingService _bookingService;
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private Customer _currentUser;

        private List<BookingHistoryItem> _bookings;
        private List<BookingHistoryItem> _filteredBookings;
        private string _searchText;
        private string _selectedStatus;
        private BookingHistoryItem _selectedBooking;

        public CustomerBookingHistoryViewModel(Customer currentUser, IBookingService bookingService,
            IRoomService roomService, IRoomTypeService roomTypeService)
        {
            _currentUser = currentUser;
            _bookingService = bookingService;
            _roomService = roomService;
            _roomTypeService = roomTypeService;

            SearchCommand = new RelayCommand(SearchBookings);
            RefreshCommand = new RelayCommand(LoadBookings);
            CancelBookingCommand = new RelayCommand(CancelBooking, CanCancelBooking);

            StatusOptions = new List<string> { "All", "Active", "Completed", "Cancelled" };
            SelectedStatus = "All";

            LoadBookings();
        }

        public List<BookingHistoryItem> Bookings
        {
            get => _bookings;
            set
            {
                _bookings = value;
                OnPropertyChanged(nameof(Bookings));
                FilterBookings();
            }
        }

        public List<BookingHistoryItem> FilteredBookings
        {
            get => _filteredBookings;
            set
            {
                _filteredBookings = value;
                OnPropertyChanged(nameof(FilteredBookings));
            }
        }

        public BookingHistoryItem SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                _selectedBooking = value;
                OnPropertyChanged(nameof(SelectedBooking));
                ((RelayCommand)CancelBookingCommand).RaiseCanExecuteChanged();
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
            }
        }

        public string SelectedStatus
        {
            get => _selectedStatus;
            set
            {
                _selectedStatus = value;
                OnPropertyChanged(nameof(SelectedStatus));
                FilterBookings();
            }
        }

        public List<string> StatusOptions { get; set; }

        public int TotalBookings => Bookings?.Count ?? 0;

        public decimal TotalSpent => Bookings?.Sum(b => b.TotalAmount) ?? 0;

        public decimal AverageBooking => TotalBookings > 0 ? TotalSpent / TotalBookings : 0;

        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand CancelBookingCommand { get; }

        private void LoadBookings()
        {
            try
            {
                // Ensure customer can only view their own bookings
                var customerBookings = _bookingService.GetBookingsByCustomer(_currentUser.CustomerID);
                var rooms = _roomService.GetAllRooms();
                var roomTypes = _roomTypeService.GetAllRoomTypes();

                Bookings = customerBookings.Select(booking =>
                {
                    var room = rooms.FirstOrDefault(r => r.RoomID == booking.RoomID);
                    var roomType = roomTypes.FirstOrDefault(rt => rt.RoomTypeID == room?.RoomTypeID);

                    return new BookingHistoryItem
                    {
                        BookingID = booking.BookingID,
                        RoomNumber = room?.RoomNumber ?? "N/A",
                        RoomTypeName = roomType?.RoomTypeName ?? "N/A",
                        CheckInDate = booking.CheckInDate,
                        CheckOutDate = booking.CheckOutDate,
                        TotalAmount = booking.TotalAmount,
                        Status = booking.BookingStatus,
                        CreatedDate = booking.CreatedDate
                    };
                }).ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading bookings: {ex.Message}");
            }
        }

        private void SearchBookings()
        {
            FilterBookings();
        }

        private void FilterBookings()
        {
            if (Bookings == null)
            {
                FilteredBookings = new List<BookingHistoryItem>();
                return;
            }

            var filtered = Bookings.AsEnumerable();

            // Filter by status
            if (!string.IsNullOrEmpty(SelectedStatus) && SelectedStatus != "All")
            {
                int statusValue = SelectedStatus switch
                {
                    "Active" => 1,
                    "Completed" => 2,
                    "Cancelled" => 0,
                    _ => -1
                };

                if (statusValue >= 0)
                {
                    filtered = filtered.Where(b => b.Status == statusValue);
                }
            }

            // Filter by search text
            if (!string.IsNullOrEmpty(SearchText))
            {
                filtered = filtered.Where(b =>
                    b.RoomNumber.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    b.BookingID.ToString().Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            FilteredBookings = filtered.ToList();
        }

        private void CancelBooking()
        {
            if (SelectedBooking != null)
            {
                var confirmationDialog = new Views.Dialogs.ConfirmationDialog(
                    $"Are you sure you want to cancel booking #{SelectedBooking.BookingID} for room {SelectedBooking.RoomNumber}?");

                if (confirmationDialog.ShowDialog() == true)
                {
                    try
                    {
                        // Update booking status to cancelled (0)
                        var booking = _bookingService.GetBookingById(SelectedBooking.BookingID);
                        if (booking != null)
                        {
                            booking.BookingStatus = 0; // Cancelled
                            _bookingService.UpdateBooking(booking);
                            LoadBookings();
                            MessageBox.Show("Booking cancelled successfully!", "Success",
                                          MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error cancelling booking: {ex.Message}", "Error",
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private bool CanCancelBooking()
        {
            return SelectedBooking != null && SelectedBooking.Status == 1; // Only active bookings can be cancelled
        }

        public class BookingHistoryItem
        {
            public int BookingID { get; set; }
            public string RoomNumber { get; set; }
            public string RoomTypeName { get; set; }
            public DateTime CheckInDate { get; set; }
            public DateTime CheckOutDate { get; set; }
            public decimal TotalAmount { get; set; }
            public int Status { get; set; }
            public DateTime CreatedDate { get; set; }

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