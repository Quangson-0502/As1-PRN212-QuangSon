using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface IRoomService
    {
        List<Room> GetAllRooms();
        Room GetRoomById(int id);
        bool AddRoom(Room room);
        bool UpdateRoom(Room room);
        bool DeleteRoom(int id);
        List<Room> SearchRooms(string searchTerm);
        bool ValidateRoom(Room room);
        bool HasActiveBookings(int roomID);
    }
}
