using System.Windows.Controls;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class CustomerBookingsControl : UserControl
    {
        public CustomerBookingsControl()
        {
            InitializeComponent();
        }

        public CustomerBookingsControl(Customer currentUser)
        {
            InitializeComponent();
            
            // Set up ViewModel asynchronously on UI thread
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                var bookingService = new BookingService(new BookingRepository());
                var roomService = new RoomService(new RoomRepository());
                var viewModel = new ViewModels.CustomerBookingsViewModel(bookingService, roomService, currentUser);
                DataContext = viewModel;
            }));
        }
    }
}