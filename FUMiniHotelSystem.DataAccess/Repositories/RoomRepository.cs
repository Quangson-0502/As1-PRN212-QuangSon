using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class RoomRepository : IRoomRepository
    {
        private readonly JsonDataService _dataService;

        public RoomRepository()
        {
            _dataService = JsonDataService.Instance;
        }

        public List<Room> GetAllRooms()
        {
            return _dataService.Rooms.Where(r => r.RoomStatus == 1).ToList();
        }

        public Room GetRoomById(int id)
        {
            return _dataService.Rooms.FirstOrDefault(r => r.RoomID == id);
        }

        public void AddRoom(Room room)
        {
            if (room.RoomID == 0)
            {
                room.RoomID = _dataService.Rooms.Count > 0 
                    ? _dataService.Rooms.Max(r => r.RoomID) + 1 
                    : 1;
            }
            _dataService.Rooms.Add(room);
            _dataService.SaveData();
        }

        public void UpdateRoom(Room room)
        {
            var existingRoom = _dataService.Rooms.FirstOrDefault(r => r.RoomID == room.RoomID);
            if (existingRoom != null)
            {
                var index = _dataService.Rooms.IndexOf(existingRoom);
                _dataService.Rooms[index] = room;
                _dataService.SaveData();
            }
        }

        public void DeleteRoom(int id)
        {
            var room = _dataService.Rooms.FirstOrDefault(r => r.RoomID == id);
            if (room != null)
            {
                room.RoomStatus = 2; // Mark as deleted
                _dataService.SaveData();
            }
        }

        public List<Room> SearchRooms(string searchTerm)
        {
            if (string.IsNullOrEmpty(searchTerm))
                return GetAllRooms();

            return _dataService.Rooms.Where(r => r.RoomStatus == 1 && 
                (r.RoomNumber.Contains(searchTerm) || 
                 r.RoomDescription.Contains(searchTerm))).ToList();
        }
    }
}
