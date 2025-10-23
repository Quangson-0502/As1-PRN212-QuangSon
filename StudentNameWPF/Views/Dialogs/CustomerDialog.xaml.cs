using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.Views.Dialogs
{
    public partial class CustomerDialog : Window
    {
        public CustomerDialog(Customer customer = null)
        {
            InitializeComponent();
            DataContext = new ViewModels.CustomerDialogViewModel(customer);
        }

        private void PhoneValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9+\\-\\s()]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}
