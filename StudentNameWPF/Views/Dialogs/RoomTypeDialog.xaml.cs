using System.Windows;
using FUMiniHotelSystem.DataAccess.Models;

namespace StudentNameWPF.Views.Dialogs
{
    public partial class RoomTypeDialog : Window
    {
        public RoomTypeDialog(RoomType roomType = null)
        {
            InitializeComponent();
            DataContext = new ViewModels.RoomTypeDialogViewModel(roomType);
        }
    }
}
