using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.DataAccess.Interfaces
{
    public interface IRoomTypeRepository
    {
        List<RoomType> GetAllRoomTypes();
        RoomType GetRoomTypeById(int id);
        void AddRoomType(RoomType roomType);
        void UpdateRoomType(RoomType roomType);
        void DeleteRoomType(int id);
    }
}