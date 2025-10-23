using System;
using System.Collections.Generic;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly IRoomTypeRepository _roomTypeRepository;

        public RoomTypeService(IRoomTypeRepository roomTypeRepository)
        {
            _roomTypeRepository = roomTypeRepository;
        }

        public List<RoomType> GetAllRoomTypes()
        {
            return _roomTypeRepository.GetAllRoomTypes();
        }

        public RoomType GetRoomTypeById(int id)
        {
            return _roomTypeRepository.GetRoomTypeById(id);
        }

        public bool AddRoomType(RoomType roomType)
        {
            if (!ValidateRoomType(roomType))
                return false;

            try
            {
                _roomTypeRepository.AddRoomType(roomType);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateRoomType(RoomType roomType)
        {
            if (!ValidateRoomType(roomType))
                return false;

            try
            {
                _roomTypeRepository.UpdateRoomType(roomType);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteRoomType(int id)
        {
            try
            {
                _roomTypeRepository.DeleteRoomType(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool ValidateRoomType(RoomType roomType)
        {
            if (roomType == null)
                return false;

            if (string.IsNullOrWhiteSpace(roomType.RoomTypeName) || roomType.RoomTypeName.Length > 100)
                return false;

            if (string.IsNullOrWhiteSpace(roomType.TypeDescription) || roomType.TypeDescription.Length > 500)
                return false;

            return true;
        }
    }
}
