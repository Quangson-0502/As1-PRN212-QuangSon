using System;
using System.Collections.Generic;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Interfaces
{
    public interface IBookingService
    {
        List<Booking> GetAllBookings();
        Booking GetBookingById(int id);
        List<Booking> GetBookingsByCustomerId(int customerId);
        List<Booking> GetBookingsByCustomer(int customerId);
        bool AddBooking(Booking booking);
        bool UpdateBooking(Booking booking);
        bool DeleteBooking(int id);
        List<Booking> GetBookingsByDateRange(DateTime startDate, DateTime endDate);
        bool ValidateBooking(Booking booking);
        void CreateBooking(Booking booking);
    }
}