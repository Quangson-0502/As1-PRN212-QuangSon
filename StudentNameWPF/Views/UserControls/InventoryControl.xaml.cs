using System.Windows.Controls;
using FUMiniHotelSystem.Business.Interfaces;
using FUMiniHotelSystem.Business.Services;
using FUMiniHotelSystem.DataAccess.Repositories;

namespace StudentNameWPF.Views.UserControls
{
    public partial class InventoryControl : UserControl
    {
        public InventoryControl()
        {
            InitializeComponent();
            
            // Set up ViewModel
            var inventoryService = new InventoryService(new InventoryRepository());
            var categoryService = new CategoryService(new CategoryRepository());
            var viewModel = new ViewModels.InventoryViewModel(inventoryService, categoryService);
            DataContext = viewModel;
        }
    }
}