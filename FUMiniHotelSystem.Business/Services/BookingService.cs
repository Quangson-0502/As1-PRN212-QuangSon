using System;
using System.Collections.Generic;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.DataAccess.Interfaces;
using FUMiniHotelSystem.DataAccess.Models;

namespace FUMiniHotelSystem.Business.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public List<Booking> GetAllBookings()
        {
            return _bookingRepository.GetAllBookings();
        }

        public Booking GetBookingById(int id)
        {
            return _bookingRepository.GetBookingById(id);
        }

        public List<Booking> GetBookingsByCustomerId(int customerId)
        {
            return _bookingRepository.GetBookingsByCustomerId(customerId);
        }

        public List<Booking> GetBookingsByCustomer(int customerId)
        {
            return _bookingRepository.GetBookingsByCustomerId(customerId);
        }

        public bool AddBooking(Booking booking)
        {
            if (!ValidateBooking(booking))
                return false;

            try
            {
                _bookingRepository.AddBooking(booking);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateBooking(Booking booking)
        {
            if (!ValidateBooking(booking))
                return false;

            try
            {
                _bookingRepository.UpdateBooking(booking);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteBooking(int id)
        {
            try
            {
                _bookingRepository.DeleteBooking(id);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void CreateBooking(Booking booking)
        {
            if (!ValidateBooking(booking))
                throw new ArgumentException("Invalid booking data");

            try
            {
                _bookingRepository.AddBooking(booking);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create booking", ex);
            }
        }

        public List<Booking> GetBookingsByDateRange(DateTime startDate, DateTime endDate)
        {
            return _bookingRepository.GetBookingsByDateRange(startDate, endDate);
        }

        public bool ValidateBooking(Booking booking)
        {
            if (booking == null)
                return false;

            if (booking.CustomerID <= 0)
                return false;

            if (booking.RoomID <= 0)
                return false;

            if (booking.CheckInDate >= booking.CheckOutDate)
                return false;

            if (booking.CheckInDate < DateTime.Today)
                return false;

            if (booking.TotalAmount < 0)
                return false;

            return true;
        }
    }
}
