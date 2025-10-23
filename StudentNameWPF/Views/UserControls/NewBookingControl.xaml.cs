using System.Windows.Controls;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class NewBookingControl : UserControl
    {
        public NewBookingControl()
        {
            InitializeComponent();
        }

        public NewBookingControl(Customer currentUser)
        {
            InitializeComponent();
            
            // Set up ViewModel asynchronously on UI thread
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                var bookingService = new BookingService(new BookingRepository());
                var customerService = new CustomerService(new CustomerRepository());
                var roomService = new RoomService(new RoomRepository());
                var viewModel = new ViewModels.NewBookingViewModel(bookingService, customerService, roomService);
                DataContext = viewModel;
                
                // Bind ComboBox data sources
                CustomerComboBox.ItemsSource = viewModel.Customers;
                RoomComboBox.ItemsSource = viewModel.Rooms;
            }));
        }
    }
}