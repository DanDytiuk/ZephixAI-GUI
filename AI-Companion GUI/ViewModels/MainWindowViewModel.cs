using AI_Companion_GUI.Infrastructure.Commands;
using AI_Companion_GUI.View;
using AI_Companion_GUI.ViewModels.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace AI_Companion_GUI.ViewModels
{
    internal class MainWindowViewModel : BaseViewModel
    {
        #region MenuBar
        public ICommand CloseAppCommand { get; }
        public ICommand OpenSettingsCommand { get; }

        private void CloseAppCommandExecute(object p)
        {
            Application.Current.Shutdown();
        }

        private void OpenSettingsCommandExecute(object p)
        {
            var window = new SettingsWindow();
            window.ShowDialog();
        }

        private bool CanCloseAppCommandExecute(object p) => true;
        private bool CanOpenSettingsCommandExecute(object p) => true;

        #endregion

        public MainWindowViewModel()
        {
            #region MenuBar

            CloseAppCommand = new LambdaCommand(CloseAppCommandExecute, CanCloseAppCommandExecute);
            OpenSettingsCommand = new LambdaCommand(OpenSettingsCommandExecute, CanOpenSettingsCommandExecute);
        
            #endregion
        }
    }
}
