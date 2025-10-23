using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class RoomManagementControl : UserControl
    {
        public RoomManagementControl()
        {
            InitializeComponent();
            
            // Set up ViewModel
            var roomService = new RoomService(new RoomRepository());
            var roomTypeRepository = new RoomTypeRepository();
            var viewModel = new ViewModels.RoomManagementViewModel(roomService, roomTypeRepository);
            DataContext = viewModel;
        }
    }
}