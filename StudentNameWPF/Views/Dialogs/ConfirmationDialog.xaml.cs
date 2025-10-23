using System.Windows;

namespace StudentNameWPF.Views.Dialogs
{
    public partial class ConfirmationDialog : Window
    {
        public ConfirmationDialog(string message)
        {
            InitializeComponent();
            DataContext = new ViewModels.ConfirmationDialogViewModel(message, this);
        }
    }
}
