using System;
using System.Windows;
using System.Windows.Controls;
using FUMiniHotelSystem.DataAccess.Models;
using StudentNameWPF.Views.UserControls;

namespace StudentNameWPF.Views
{
    public partial class AdminMainWindow : Window
    {
        private Customer _currentUser;

        public AdminMainWindow(Customer user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            MainContent.Children.Clear();
            var dashboardControl = new AdminDashboardControl();
            MainContent.Children.Add(dashboardControl);
        }

        private void DashboardButton_Click(object sender, RoutedEventArgs e)
        {
            LoadDashboard();
        }

        private void ReservationButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var reservationControl = new ReservationManagementControl();
            MainContent.Children.Add(reservationControl);
        }

        private void CustomersButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var customersControl = new CustomerManagementControl();
            MainContent.Children.Add(customersControl);
        }

        private void RoomsButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var roomsControl = new RoomManagementControl();
            MainContent.Children.Add(roomsControl);
        }

        private void InventoryButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var inventoryControl = new InventoryControl();
            MainContent.Children.Add(inventoryControl);
        }

        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Children.Clear();
            var reportControl = new ReportControl();
            MainContent.Children.Add(reportControl);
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

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            // Show user profile popup
            var profileWindow = new UserProfileWindow(_currentUser);
            profileWindow.Owner = this;
            profileWindow.ShowDialog();
        }
    }
}
