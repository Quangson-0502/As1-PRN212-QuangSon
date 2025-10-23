using System;
using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.DataAccess.Interfaces
{
    public interface IBookingRepository
    {
        List<Booking> GetAllBookings();
        Booking GetBookingById(int id);
        List<Booking> GetBookingsByCustomerId(int customerId);
        void AddBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(int id);
        List<Booking> GetBookingsByDateRange(DateTime startDate, DateTime endDate);
    }
}
