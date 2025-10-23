using System;
using System.Windows;
using System.Windows.Controls;
using FUMiniHotelSystem.DataAccess.Models;
using StudentNameWPF.Views.UserControls;

namespace StudentNameWPF.Views
{
    public partial class CustomerMainWindow : Window
    {
        private Customer _currentUser;

        public CustomerMainWindow(Customer user)
        {
            InitializeComponent();
            _currentUser = user;
            WelcomeText.Text = $"Welcome, {user.CustomerFullName}";
            LoadProfile();
        }

        private void LoadProfile()
        {
            MainContent.Children.Clear();
            var profileControl = new CustomerProfileControl(_currentUser);
            MainContent.Children.Add(profileControl);
            PageTitle.Text = "My Profile";
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            LoadProfile();
        }

        private void BookingsButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var bookingsControl = new CustomerBookingsControl(_currentUser);
            MainContent.Children.Add(bookingsControl);
            PageTitle.Text = "My Bookings";
        }

        private void NewBookingButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var newBookingControl = new NewBookingControl(_currentUser);
            MainContent.Children.Add(newBookingControl);
            PageTitle.Text = "New Booking";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Are you sure you want to logout?", "Logout", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            
            if (result == MessageBoxResult.Yes)
            {
                var loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}
