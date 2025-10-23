using System;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Windows.Input;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Models;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class CustomerProfileControl : UserControl
    {
        public CustomerProfileControl(Customer currentUser)
        {
            InitializeComponent();
            
            // Set up ViewModel asynchronously on UI thread
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                var customerService = new CustomerService(new CustomerRepository());
                var viewModel = new ViewModels.CustomerProfileViewModel(currentUser, customerService);
                DataContext = viewModel;
            }));
        }

        private void PhoneValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9+\\-\\s()]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}