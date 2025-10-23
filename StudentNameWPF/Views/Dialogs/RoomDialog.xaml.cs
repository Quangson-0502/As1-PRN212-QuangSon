using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.Views.Dialogs
{
    public partial class RoomDialog : Window
    {
        public RoomDialog(Room room = null)
        {
            InitializeComponent();
            DataContext = new ViewModels.RoomDialogViewModel(room);
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void DecimalValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.]+");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}
