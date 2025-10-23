using System;
using System.Collections.Generic;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService(IRoomRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public List<Room> GetAllRooms()
        {
            return _roomRepository.GetAllRooms();
        }

        public Room GetRoomById(int id)
        {
            return _roomRepository.GetRoomById(id);
        }

        public bool AddRoom(Room room)
        {
            if (!ValidateRoom(room))
                return false;

            try
            {
                _roomRepository.AddRoom(room);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateRoom(Room room)
        {
            if (!ValidateRoom(room))
                return false;

            try
            {
                _roomRepository.UpdateRoom(room);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteRoom(int id)
        {
            try
            {
                _roomRepository.DeleteRoom(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<Room> SearchRooms(string searchTerm)
        {
            return _roomRepository.SearchRooms(searchTerm);
        }

        public bool HasActiveBookings(int roomID)
        {
            // Check if room has any active bookings
            // This would typically check against booking repository
            // For now, we'll return false as a placeholder
            // In a real implementation, this would check the booking repository
            return false;
        }

        public bool ValidateRoom(Room room)
        {
            if (room == null)
                return false;

            if (string.IsNullOrWhiteSpace(room.RoomNumber) || room.RoomNumber.Length > 50)
                return false;

            if (string.IsNullOrWhiteSpace(room.RoomDescription) || room.RoomDescription.Length > 220)
                return false;

            if (room.RoomMaxCapacity <= 0)
                return false;

            if (room.RoomPricePerDate < 0)
                return false;

            if (room.RoomTypeID <= 0)
                return false;

            return true;
        }
    }
}
