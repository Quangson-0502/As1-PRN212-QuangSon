using System.Windows;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.Views
{
    public partial class UserProfileWindow : Window
    {
        public UserProfileWindow(Customer customer)
        {
            InitializeComponent();
            UserNameText.Text = customer.CustomerFullName;
            UserEmailText.Text = customer.EmailAddress;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
