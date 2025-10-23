using System.ComponentModel;
using System.Windows;
using System.Windows.Input;

namespace StudentNameWPF.ViewModels
{
    public class ConfirmationDialogViewModel : BaseViewModel
    {
        private Window _dialogWindow;

        public ConfirmationDialogViewModel(string message, Window dialogWindow = null)
        {
            Message = message;
            _dialogWindow = dialogWindow;
            YesCommand = new RelayCommand(Yes);
            NoCommand = new RelayCommand(No);
        }

        public string Message { get; set; }
        public ICommand YesCommand { get; }
        public ICommand NoCommand { get; }

        private void Yes()
        {
            if (_dialogWindow != null)
            {
                _dialogWindow.DialogResult = true;
                _dialogWindow.Close();
            }
        }

        private void No()
        {
            if (_dialogWindow != null)
            {
                _dialogWindow.DialogResult = false;
                _dialogWindow.Close();
            }
        }
    }
}
