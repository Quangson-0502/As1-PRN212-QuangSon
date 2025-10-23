using System;
using System.Windows;
using FUMiniHotelSystem.DataAccess.Models;
using StudentNameWPF.ViewModels;

namespace StudentNameWPF.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            DataContext = new LoginViewModel();
            ((LoginViewModel)DataContext).LoginSuccessful += OnLoginSuccessful;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel)
            {
                viewModel.Password = PasswordBox.Password;
            }
        }

        private void OnLoginSuccessful(object sender, Customer customer)
        {
            // Hide login window
            this.Hide();
            
            // Open main window based on user role
            if (customer.EmailAddress == "admin@FUMiniHotelSystem.com")
            {
                var adminWindow = new AdminMainWindow(customer);
                adminWindow.Show();
            }
            else
            {
                var customerWindow = new CustomerMainWindow(customer);
                customerWindow.Show();
            }
            
            // Close login window
            this.Close();
        }
    }
}
