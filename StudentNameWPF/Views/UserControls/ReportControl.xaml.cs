using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class ReportControl : UserControl
    {
        public ReportControl()
        {
            InitializeComponent();
            
            // Set up ViewModel
            var bookingService = new BookingService(new BookingRepository());
            var customerService = new CustomerService(new CustomerRepository());
            var roomService = new RoomService(new RoomRepository());
            var viewModel = new ViewModels.ReportsViewModel(bookingService, customerService, roomService);
            DataContext = viewModel;
        }
    }
}