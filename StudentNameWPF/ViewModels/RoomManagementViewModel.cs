using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.ViewModels
{
    public class RoomManagementViewModel : BaseViewModel
    {
        private readonly IRoomService _roomService;
        private readonly IRoomTypeRepository _roomTypeRepository;

        private List<Room> _rooms;
        private Room _selectedRoom;
        private string _searchText;
        private List<Room> _filteredRooms;
        private List<RoomType> _roomTypes;

        public RoomManagementViewModel(IRoomService roomService, IRoomTypeRepository roomTypeRepository)
        {
            _roomService = roomService;
            _roomTypeRepository = roomTypeRepository;
            LoadRooms();
            LoadRoomTypes();
            
            AddRoomCommand = new RelayCommand(AddRoom);
            EditRoomCommand = new RelayCommand(EditRoom, CanEditRoom);
            DeleteRoomCommand = new RelayCommand(DeleteRoom, CanDeleteRoom);
            SearchCommand = new RelayCommand(SearchRooms);
            RefreshCommand = new RelayCommand(LoadRooms);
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

        public List<Room> FilteredRooms
        {
            get => _filteredRooms;
            set
            {
                _filteredRooms = value;
                OnPropertyChanged();
            }
        }

        public Room SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                OnPropertyChanged();
                ((RelayCommand)EditRoomCommand).RaiseCanExecuteChanged();
                ((RelayCommand)DeleteRoomCommand).RaiseCanExecuteChanged();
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

        public List<RoomType> RoomTypes
        {
            get => _roomTypes;
            set
            {
                _roomTypes = value;
                OnPropertyChanged();
            }
        }

        public ICommand AddRoomCommand { get; }
        public ICommand EditRoomCommand { get; }
        public ICommand DeleteRoomCommand { get; }
        public ICommand SearchCommand { get; }
        public ICommand RefreshCommand { get; }

        private void LoadRooms()
        {
            try
            {
                Rooms = _roomService.GetAllRooms();
                FilteredRooms = Rooms;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading rooms: {ex.Message}");
            }
        }

        private void LoadRoomTypes()
        {
            try
            {
                RoomTypes = _roomTypeRepository.GetAllRoomTypes();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading room types: {ex.Message}");
            }
        }

        private void AddRoom()
        {
            var dialog = new Views.Dialogs.RoomDialog();
            if (dialog.ShowDialog() == true)
            {
                LoadRooms();
            }
        }

        private void EditRoom()
        {
            if (SelectedRoom != null)
            {
                var dialog = new Views.Dialogs.RoomDialog(SelectedRoom);
                if (dialog.ShowDialog() == true)
                {
                    LoadRooms();
                }
            }
        }

        private bool CanEditRoom()
        {
            return SelectedRoom != null;
        }

        private void DeleteRoom()
        {
            if (SelectedRoom != null)
            {
                // Check if room has active bookings
                var hasActiveBookings = _roomService.HasActiveBookings(SelectedRoom.RoomID);
                if (hasActiveBookings)
                {
                    MessageBox.Show("Cannot delete room with active bookings.", "Error", 
                                  MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var confirmationDialog = new Views.Dialogs.ConfirmationDialog(
                    $"Are you sure you want to delete room '{SelectedRoom.RoomNumber}'?\n\nThis action cannot be undone.");
                
                if (confirmationDialog.ShowDialog() == true)
                {
                    try
                    {
                        _roomService.DeleteRoom(SelectedRoom.RoomID);
                        LoadRooms();
                        MessageBox.Show("Room deleted successfully.", "Success", 
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error deleting room: {ex.Message}", "Error", 
                                      MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private bool CanDeleteRoom()
        {
            return SelectedRoom != null;
        }

        private void SearchRooms()
        {
            if (string.IsNullOrEmpty(SearchText))
            {
                FilteredRooms = Rooms;
            }
            else
            {
                FilteredRooms = _roomService.SearchRooms(SearchText);
            }
        }
    }
}