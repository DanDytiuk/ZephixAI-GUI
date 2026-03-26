using AI_Companion_GUI.Infrastructure.Commands;
using AI_Companion_GUI.ViewModels.Base;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using static AI_Companion_GUI.Model.SettingsModel;

namespace AI_Companion_GUI.ViewModels
{
    internal class SettingsWindowViewModel : BaseViewModel
    {
        #region Commands Unit

        public ICommand SaveMicrophoneCommand { get; }
        private bool CanSaveMicrophoneCommandExecute(object p) => true;

        #endregion

        #region ComboBox



        #endregion

        #region Property Changed



        #endregion

        #region Collections

        public ObservableCollection<MicrophoneItem> Microphones { get; set; }
        public MicrophoneItem SelectedMicrophone { get; set; }
        public Action CloseAction { get; internal set; }

        #endregion

        #region Main functions

        private void LoadMicrophones()
        {
            var devices = MicrophoneManager.GetMicrophones();

            Microphones = new ObservableCollection<MicrophoneItem>(
                devices.Select(d => new MicrophoneItem
                {
                    Id = d.Id,
                    Name = d.Name
                })
            );
        }

        private void SaveMicrophone(object obj)
        {
            if (SelectedMicrophone == null)
            {
                MessageBox.Show("Оберіть мікрофон");
                return;
            }

            MicrophoneWriteToCFG.SaveMicrophone(
                SelectedMicrophone.Id,
                SelectedMicrophone.Name
            );

            MessageBox.Show("Мікрофон збережено!");
        }

        #endregion

        #region Database functions



        #endregion


        #region Constructor

        public SettingsWindowViewModel()
        {
            SaveMicrophoneCommand = new LambdaCommand(SaveMicrophone, CanSaveMicrophoneCommandExecute);
            LoadMicrophones();
        }

        #endregion

    }
}
