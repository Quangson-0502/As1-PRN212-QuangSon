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
    public class NewBookingViewModel : BaseViewModel
    {
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService;
        private readonly IRoomService _roomService;

        private List<Customer> _customers;
        private List<Room> _rooms;
        private Customer _selectedCustomer;
        private Room _selectedRoom;
        private DateTime _checkInDate = DateTime.Today;
        private DateTime _checkOutDate = DateTime.Today.AddDays(1);
        private decimal _totalAmount;
        private bool _isMessageVisible;
        private string _message;

        public NewBookingViewModel(IBookingService bookingService, ICustomerService customerService, IRoomService roomService)
        {
            _bookingService = bookingService;
            _customerService = customerService;
            _roomService = roomService;
            
            LoadCustomers();
            LoadRooms();
            
            CreateBookingCommand = new RelayCommand(CreateBooking, CanCreateBooking);
            ClearCommand = new RelayCommand(ClearForm);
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

        public Customer SelectedCustomer
        {
            get => _selectedCustomer;
            set
            {
                _selectedCustomer = value;
                OnPropertyChanged();
                ((RelayCommand)CreateBookingCommand).RaiseCanExecuteChanged();
            }
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
                CalculateTotalAmount();
                ((RelayCommand)CreateBookingCommand).RaiseCanExecuteChanged();
            }
        }

        public DateTime CheckInDate
        {
            get => _checkInDate;
            set
            {
                _checkInDate = value;
                OnPropertyChanged();
                CalculateTotalAmount();
                ((RelayCommand)CreateBookingCommand).RaiseCanExecuteChanged();
            }
        }

        public DateTime CheckOutDate
        {
            get => _checkOutDate;
            set
            {
                _checkOutDate = value;
                OnPropertyChanged();
                CalculateTotalAmount();
                ((RelayCommand)CreateBookingCommand).RaiseCanExecuteChanged();
            }
        }

        public decimal TotalAmount
        {
            get => _totalAmount;
            set
            {
                _totalAmount = value;
                OnPropertyChanged();
            }
        }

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

        public ICommand CreateBookingCommand { get; }
        public ICommand ClearCommand { get; }

        private void LoadCustomers()
        {
            try
            {
                Customers = _customerService.GetAllCustomers();
            }
            catch (Exception ex)
            {
                ShowMessage($"Error loading customers: {ex.Message}", true);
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
                ShowMessage($"Error loading rooms: {ex.Message}", true);
            }
        }

        private void CalculateTotalAmount()
        {
            if (SelectedRoom != null && CheckInDate < CheckOutDate)
            {
                var days = (CheckOutDate - CheckInDate).Days;
                TotalAmount = SelectedRoom.RoomPricePerDate * days;
            }
            else
            {
                TotalAmount = 0;
            }
        }

        private void CreateBooking()
        {
            try
            {
                if (SelectedCustomer == null || SelectedRoom == null)
                {
                    ShowMessage("Please select a customer and room.", true);
                    return;
                }

                if (CheckInDate >= CheckOutDate)
                {
                    ShowMessage("Check-out date must be after check-in date.", true);
                    return;
                }

                var booking = new Booking
                {
                    CustomerID = SelectedCustomer.CustomerID,
                    RoomID = SelectedRoom.RoomID,
                    CheckInDate = CheckInDate,
                    CheckOutDate = CheckOutDate,
                    TotalAmount = TotalAmount,
                    BookingStatus = 1, // Active
                    CreatedDate = DateTime.Now
                };

                _bookingService.CreateBooking(booking);
                ShowMessage("Booking created successfully!", true);
                ClearForm();
            }
            catch (ArgumentException ex)
            {
                ShowMessage($"Invalid booking data: {ex.Message}", true);
            }
            catch (InvalidOperationException ex)
            {
                ShowMessage($"Failed to create booking: {ex.Message}", true);
            }
            catch (Exception ex)
            {
                ShowMessage($"Error creating booking: {ex.Message}", true);
            }
        }

        private bool CanCreateBooking()
        {
            return SelectedCustomer != null && 
                   SelectedRoom != null && 
                   CheckInDate < CheckOutDate &&
                   CheckInDate >= DateTime.Today;
        }

        private void ClearForm()
        {
            SelectedCustomer = null;
            SelectedRoom = null;
            CheckInDate = DateTime.Today;
            CheckOutDate = DateTime.Today.AddDays(1);
            TotalAmount = 0;
            ShowMessage("Form cleared successfully.", true);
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
