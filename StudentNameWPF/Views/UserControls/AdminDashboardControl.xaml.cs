using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class AdminDashboardControl : UserControl
    {
        public AdminDashboardControl()
        {
            InitializeComponent();
            
            // Set up ViewModel
            var customerService = new CustomerService(new CustomerRepository());
            var roomService = new RoomService(new RoomRepository());
            var bookingService = new BookingService(new BookingRepository());
            var inventoryService = new InventoryService(new InventoryRepository());
            var viewModel = new ViewModels.AdminDashboardViewModel(customerService, roomService, bookingService, inventoryService);
            DataContext = viewModel;
        }
    }
}