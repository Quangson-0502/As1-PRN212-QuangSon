using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface IRoomTypeService
    {
        List<RoomType> GetAllRoomTypes();
        RoomType GetRoomTypeById(int id);
        bool AddRoomType(RoomType roomType);
        bool UpdateRoomType(RoomType roomType);
        bool DeleteRoomType(int id);
        bool ValidateRoomType(RoomType roomType);
    }
}
