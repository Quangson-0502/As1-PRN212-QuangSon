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
    public class BookingManagementViewModel : BaseViewModel
    {
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;

        private List<Booking> _bookings;
        private Booking _selectedBooking;
        private string _searchText;
        private List<Booking> _filteredBookings;
        private List<Customer> _customers;
        private List<Room> _rooms;
        private string _selectedFilter = "All"; // All, Active, Cancelled
        private bool _isMessageVisible;
        private string _message;

        public BookingManagementViewModel(IBookingService bookingService, ICustomerService customerService, IRoomService roomService)
        {
            _bookingService = bookingService;
            _customerService = customerService;
            _roomService = roomService;
            LoadBookings();
            LoadCustomers();
            LoadRooms();

            AddBookingCommand = new RelayCommand(AddBooking);
            EditBookingCommand = new RelayCommand(EditBooking, CanEditBooking);
            CancelBookingCommand = new RelayCommand(CancelBooking, CanCancelBooking);
            SearchCommand = new RelayCommand(SearchBookings);
            RefreshCommand = new RelayCommand(LoadBookings);
            FilterCommand = new RelayCommand(FilterBookings);
            CreateBookingCommand = new RelayCommand(CreateBooking);
            ClearCommand = new RelayCommand(ClearForm);
        }

        public List<Booking> Bookings
        {
            get => _bookings;
            set
            {
                _bookings = value;
                OnPropertyChanged();
            }
        }

        public List<Booking> FilteredBookings
        {
            get => _filteredBookings;
            set
            {
                _filteredBookings = value;
                OnPropertyChanged();
            }
        }

        public Booking SelectedBooking
        {
            get => _selectedBooking;
            set
            {
                _selectedBooking = value;
                OnPropertyChanged();
                ((RelayCommand)EditBookingCommand).RaiseCanExecuteChanged();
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

        public List<Customer> Customers
        {
            get => _customers;
            set
            {
                _customers = value;
                OnPropertyChanged();
            }
        }

        public List<Room> Rooms
        {
            get => _rooms;
            set
            {
                _rooms = value;
                OnPropertyChanged();
            }
        }

        public string SelectedFilter
        {
            get => _selectedFilter;
            set
            {
                _selectedFilter = value;
                OnPropertyChanged();
                FilterBookings();
            }
        }

        public List<string> FilterOptions => new List<string> { "All", "Active", "Cancelled" };

        public bool IsMessageVisible
        {
            get => _isMessageVisible;
            set
            {
                _isMessageVisible = value;
                OnPropertyChanged();
            }
        }

        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddBookingCommand { get; }
        public ICommand EditBookingCommand { get; }
        public ICommand CancelBookingCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand FilterCommand { get; }
        public ICommand CreateBookingCommand { get; }
        public ICommand ClearCommand { get; }

        private void LoadBookings()
        {
            try
            {
                Bookings = _bookingService.GetAllBookings();
                FilteredBookings = Bookings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading bookings: {ex.Message}");
            }
        }

        private void LoadCustomers()
        {
            try
            {
                Customers = _customerService.GetAllCustomers();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading customers: {ex.Message}");
            }
        }

        private void LoadRooms()
        {
            try
            {
                Rooms = _roomService.GetAllRooms();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading rooms: {ex.Message}");
            }
        }

        private void AddBooking()
        {
            // This will be handled by the UI to open a dialog
        }

        private void EditBooking()
        {
            if (SelectedBooking != null)
            {
                // This will be handled by the UI to open a dialog
            }
        }

        private bool CanEditBooking()
        {
            return SelectedBooking != null && SelectedBooking.BookingStatus == 1; // Only active bookings
        }

        private void CancelBooking()
        {
            if (SelectedBooking != null)
            {
                // This will be handled by the UI to show confirmation dialog
            }
        }

        private bool CanCancelBooking()
        {
            return SelectedBooking != null && SelectedBooking.BookingStatus == 1; // Only active bookings
        }

        private void SearchBookings()
        {
            if (string.IsNullOrEmpty(SearchText))
            {
                FilteredBookings = Bookings;
            }
            else
            {
                // Search by customer name, room number, or booking ID
                FilteredBookings = Bookings.Where(b =>
                {
                    var customer = Customers.FirstOrDefault(c => c.CustomerID == b.CustomerID);
                    var room = Rooms.FirstOrDefault(r => r.RoomID == b.RoomID);
                    return (customer?.CustomerFullName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                           (room?.RoomNumber?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true) ||
                           b.BookingID.ToString().Contains(SearchText);
                }).ToList();
            }
        }

        private void FilterBookings()
        {
            var filtered = Bookings;

            if (SelectedFilter == "Active")
            {
                filtered = filtered.Where(b => b.BookingStatus == 1).ToList();
            }
            else if (SelectedFilter == "Cancelled")
            {
                filtered = filtered.Where(b => b.BookingStatus == 2).ToList();
            }

            FilteredBookings = filtered;
        }

        public string GetCustomerName(int customerId)
        {
            var customer = Customers.FirstOrDefault(c => c.CustomerID == customerId);
            return customer?.CustomerFullName ?? "Unknown";
        }

        public string GetRoomNumber(int roomId)
        {
            var room = Rooms.FirstOrDefault(r => r.RoomID == roomId);
            return room?.RoomNumber ?? "Unknown";
        }

        private void CreateBooking()
        {
            try
            {
                // This method will be implemented to create a new booking
                ShowMessage("Create booking functionality will be implemented here.", true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error creating booking: {ex.Message}", true);
            }
        }

        private void ClearForm()
        {
            try
            {
                SearchText = string.Empty;
                SelectedBooking = null;
                SelectedFilter = "All";
                ShowMessage("Form cleared successfully.", true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error clearing form: {ex.Message}", true);
            }
        }

        private void ShowMessage(string message, bool isVisible)
        {
            Message = message;
            IsMessageVisible = isVisible;

            // Auto-hide message after 3 seconds
            if (isVisible)
            {
                System.Threading.Tasks.Task.Delay(3000).ContinueWith(_ =>
                {
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        IsMessageVisible = false;
                    });
                });
            }
        }
    }
}