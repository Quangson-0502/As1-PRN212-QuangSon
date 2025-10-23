using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class CustomerBookingHistoryControl : UserControl
    {
        public CustomerBookingHistoryControl(Customer currentUser)
        {
            InitializeComponent();
            
            // Set up ViewModel
            var bookingService = new BookingService(new BookingRepository());
            var roomService = new RoomService(new RoomRepository());
            var roomTypeService = new RoomTypeService(new RoomTypeRepository());
            var viewModel = new ViewModels.CustomerBookingHistoryViewModel(currentUser, bookingService, roomService, roomTypeService);
            DataContext = viewModel;
        }
    }
}
