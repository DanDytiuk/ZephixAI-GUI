using AI_Companion_GUI.ViewModels;
using System.Windows;

namespace AI_Companion_GUI.View
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        public SettingsWindow()
        {
            InitializeComponent();
            var vm = new SettingsWindowViewModel
            {
                CloseAction = Close
            };

            DataContext = vm;
        }
    }
}
