using System;
using System.Collections.Generic;
using System.Linq;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Services;

namespace FUMiniHotelSystem.DataAccess.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly JsonDataService _dataService;

        public BookingRepository()
        {
            _dataService = JsonDataService.Instance;
        }

        public List<Booking> GetAllBookings()
        {
            return _dataService.Bookings.Where(b => b.BookingStatus == 1).ToList();
        }

        public Booking GetBookingById(int id)
        {
            return _dataService.Bookings.FirstOrDefault(b => b.BookingID == id);
        }

        public List<Booking> GetBookingsByCustomerId(int customerId)
        {
            return _dataService.Bookings.Where(b => b.CustomerID == customerId && b.BookingStatus == 1).ToList();
        }

        public void AddBooking(Booking booking)
        {
            if (booking.BookingID == 0)
            {
                booking.BookingID = _dataService.Bookings.Count > 0 
                    ? _dataService.Bookings.Max(b => b.BookingID) + 1 
                    : 1;
            }
            _dataService.Bookings.Add(booking);
            _dataService.SaveData();
        }

        public void UpdateBooking(Booking booking)
        {
            var existingBooking = _dataService.Bookings.FirstOrDefault(b => b.BookingID == booking.BookingID);
            if (existingBooking != null)
            {
                var index = _dataService.Bookings.IndexOf(existingBooking);
                _dataService.Bookings[index] = booking;
                _dataService.SaveData();
            }
        }

        public void DeleteBooking(int id)
        {
            var booking = _dataService.Bookings.FirstOrDefault(b => b.BookingID == id);
            if (booking != null)
            {
                booking.BookingStatus = 2; // Mark as cancelled
                _dataService.SaveData();
            }
        }

        public List<Booking> GetBookingsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _dataService.Bookings.Where(b => b.BookingStatus == 1 && 
                b.CheckInDate >= startDate && b.CheckOutDate <= endDate).ToList();
        }
    }
}
