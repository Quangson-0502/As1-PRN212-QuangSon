using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.ViewModels
{
    public class RoomDialogViewModel : BaseViewModel
    {
        private readonly IRoomService _roomService;
        private readonly IRoomTypeService _roomTypeService;
        private Room _room;
        private bool _isEditMode;

        public RoomDialogViewModel(Room room = null)
        {
            _roomService = new RoomService(new RoomRepository());
            _roomTypeService = new RoomTypeService(new RoomTypeRepository());
            _isEditMode = room != null;
            _room = room ?? new Room();
            
            LoadRoomTypes();
            
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            
            DialogTitle = _isEditMode ? "Edit Room" : "Add New Room";
        }

        public string DialogTitle { get; set; }
        
        public List<RoomType> RoomTypes { get; set; }
        
        public int RoomID
        {
            get => _room.RoomID;
            set
            {
                _room.RoomID = value;
                OnPropertyChanged(nameof(RoomID));
            }
        }

        public string RoomNumber
        {
            get => _room.RoomNumber;
            set
            {
                _room.RoomNumber = value;
                OnPropertyChanged(nameof(RoomNumber));
            }
        }

        public string RoomDescription
        {
            get => _room.RoomDescription;
            set
            {
                _room.RoomDescription = value;
                OnPropertyChanged(nameof(RoomDescription));
            }
        }

        public int RoomMaxCapacity
        {
            get => _room.RoomMaxCapacity;
            set
            {
                _room.RoomMaxCapacity = value;
                OnPropertyChanged(nameof(RoomMaxCapacity));
            }
        }

        public decimal RoomPricePerDate
        {
            get => _room.RoomPricePerDate;
            set
            {
                _room.RoomPricePerDate = value;
                OnPropertyChanged(nameof(RoomPricePerDate));
            }
        }

        public int SelectedRoomTypeID
        {
            get => _room.RoomTypeID;
            set
            {
                _room.RoomTypeID = value;
                OnPropertyChanged(nameof(SelectedRoomTypeID));
            }
        }

        public int RoomStatus
        {
            get => _room.RoomStatus;
            set
            {
                _room.RoomStatus = value;
                OnPropertyChanged(nameof(RoomStatus));
            }
        }

        private string _message;
        public string Message
        {
            get => _message;
            set
            {
                _message = value;
                OnPropertyChanged(nameof(Message));
            }
        }

        private bool _isMessageVisible;
        public bool IsMessageVisible
        {
            get => _isMessageVisible;
            set
            {
                _isMessageVisible = value;
                OnPropertyChanged(nameof(IsMessageVisible));
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private void LoadRoomTypes()
        {
            RoomTypes = _roomTypeService.GetAllRoomTypes().ToList();
        }

        private void Save()
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(RoomNumber))
                {
                    ShowMessage("Room number is required.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(RoomDescription))
                {
                    ShowMessage("Room description is required.");
                    return;
                }

                if (RoomMaxCapacity <= 0)
                {
                    ShowMessage("Max capacity must be greater than 0.");
                    return;
                }

                if (RoomPricePerDate <= 0)
                {
                    ShowMessage("Price per date must be greater than 0.");
                    return;
                }

                if (SelectedRoomTypeID <= 0)
                {
                    ShowMessage("Please select a room type.");
                    return;
                }

                if (_isEditMode)
                {
                    _roomService.UpdateRoom(_room);
                    ShowMessage("Room updated successfully!");
                }
                else
                {
                    _roomService.AddRoom(_room);
                    ShowMessage("Room added successfully!");
                }
                
                DialogResult = true;
            }
            catch (Exception ex)
            {
                ShowMessage($"Error: {ex.Message}");
            }
        }

        private bool CanSave()
        {
            return !string.IsNullOrWhiteSpace(RoomNumber) &&
                   !string.IsNullOrWhiteSpace(RoomDescription) &&
                   RoomMaxCapacity > 0 &&
                   RoomPricePerDate > 0;
        }

        private void Cancel()
        {
            DialogResult = false;
        }

        private void ShowMessage(string message)
        {
            Message = message;
            IsMessageVisible = true;
        }

        public bool? DialogResult { get; set; }

    }
}
