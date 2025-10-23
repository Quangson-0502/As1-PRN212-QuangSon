using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class ReservationManagementControl : UserControl
    {
        public ReservationManagementControl()
        {
            InitializeComponent();
            
            // Set up ViewModel
            var bookingService = new BookingService(new BookingRepository());
            var customerService = new CustomerService(new CustomerRepository());
            var roomService = new RoomService(new RoomRepository());
            var viewModel = new ViewModels.BookingManagementViewModel(bookingService, customerService, roomService);
            DataContext = viewModel;
        }
    }
}