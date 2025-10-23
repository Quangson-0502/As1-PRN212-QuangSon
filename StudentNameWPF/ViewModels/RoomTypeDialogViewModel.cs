using System;
using System.ComponentModel;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.ViewModels
{
    public class RoomTypeDialogViewModel : BaseViewModel
    {
        private readonly IRoomTypeService _roomTypeService;
        private RoomType _roomType;
        private bool _isEditMode;

        public RoomTypeDialogViewModel(RoomType roomType = null)
        {
            _roomTypeService = new RoomTypeService(new RoomTypeRepository());
            _isEditMode = roomType != null;
            _roomType = roomType ?? new RoomType();
            
            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(Cancel);
            
            DialogTitle = _isEditMode ? "Edit Room Type" : "Add New Room Type";
        }

        public string DialogTitle { get; set; }
        
        public int RoomTypeID
        {
            get => _roomType.RoomTypeID;
            set
            {
                _roomType.RoomTypeID = value;
                OnPropertyChanged(nameof(RoomTypeID));
            }
        }

        public string RoomTypeName
        {
            get => _roomType.RoomTypeName;
            set
            {
                _roomType.RoomTypeName = value;
                OnPropertyChanged(nameof(RoomTypeName));
            }
        }

        public string TypeDescription
        {
            get => _roomType.TypeDescription;
            set
            {
                _roomType.TypeDescription = value;
                OnPropertyChanged(nameof(TypeDescription));
            }
        }

        public string TypeNote
        {
            get => _roomType.TypeNote;
            set
            {
                _roomType.TypeNote = value;
                OnPropertyChanged(nameof(TypeNote));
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

        private void Save()
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(RoomTypeName))
                {
                    ShowMessage("Room type name is required.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(TypeDescription))
                {
                    ShowMessage("Type description is required.");
                    return;
                }

                if (_isEditMode)
                {
                    _roomTypeService.UpdateRoomType(_roomType);
                    ShowMessage("Room Type updated successfully!");
                }
                else
                {
                    _roomTypeService.AddRoomType(_roomType);
                    ShowMessage("Room Type added successfully!");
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
            return !string.IsNullOrWhiteSpace(RoomTypeName) &&
                   !string.IsNullOrWhiteSpace(TypeDescription);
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