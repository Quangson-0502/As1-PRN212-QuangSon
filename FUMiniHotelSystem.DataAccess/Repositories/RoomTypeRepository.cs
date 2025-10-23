using System;
using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        private readonly JsonDataService _dataService;

        public RoomTypeRepository()
        {
            _dataService = JsonDataService.Instance;
        }

        public List<RoomType> GetAllRoomTypes()
        {
            return _dataService.RoomTypes.ToList();
        }

        public RoomType GetRoomTypeById(int id)
        {
            return _dataService.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == id);
        }

        public void AddRoomType(RoomType roomType)
        {
            if (roomType.RoomTypeID == 0)
            {
                roomType.RoomTypeID = _dataService.RoomTypes.Count > 0 
                    ? _dataService.RoomTypes.Max(rt => rt.RoomTypeID) + 1 
                    : 1;
            }
            _dataService.RoomTypes.Add(roomType);
            _dataService.SaveData();
        }

        public void UpdateRoomType(RoomType roomType)
        {
            var existingRoomType = _dataService.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == roomType.RoomTypeID);
            if (existingRoomType != null)
            {
                var index = _dataService.RoomTypes.IndexOf(existingRoomType);
                _dataService.RoomTypes[index] = roomType;
                _dataService.SaveData();
            }
        }

        public void DeleteRoomType(int id)
        {
            var roomType = _dataService.RoomTypes.FirstOrDefault(rt => rt.RoomTypeID == id);
            if (roomType != null)
            {
                _dataService.RoomTypes.Remove(roomType);
                _dataService.SaveData();
            }
        }
    }
}