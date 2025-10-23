using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class CustomerManagementControl : UserControl
    {
        public CustomerManagementControl()
        {
            InitializeComponent();
            
            // Set up ViewModel
            var customerService = new CustomerService(new CustomerRepository());
            var viewModel = new ViewModels.CustomerManagementViewModel(customerService);
            DataContext = viewModel;
        }
    }
}
