using Diplom.Base;
using Diplom.Controls;
using Diplom.Infrastructures;
using Diplom.Models.Service;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Diplom.ViewModels
{
    public class CalculateWindowViewModel : WindowBaseViewModel
    {
        #region Variables
        bool _calculateMenuPage;
        private UserControlModel<BaseViewModel> _currentView;
        #endregion

        private FrameworkElement _contentControlView;
        public FrameworkElement ContentControlView
        {
            get { return _contentControlView; }
            set
            {
                _contentControlView = value;
                OnPropertyChanged("ContentControlView");
            }
        }


        public CalculateWindowViewModel()
        {
            ShowCalculateButtonCommand = new RelayCommand(ShowCalculateButtom);
            ShowFirstFormulViewButtonCommand = new RelayCommand(ShowFirstFormullButtom);
        }

        #region methods
        private void ShowFirstFormullButtom(object obj)
        {
            ContentControlView = new CalculateOfCircuitResistancePhaseZeroControl();                       
        }

        private void ShowCalculateButtom(object obj) => CalculateMenuShow = !CalculateMenuShow;
        #endregion

        #region GetSet
        public bool CalculateMenuShow
        {
            get { return _calculateMenuPage; }
            set
            {
                _calculateMenuPage = value;
                OnPropertyChanged(nameof(CalculateMenuShow));
            }
        }
        #endregion

        #region ButtonCommand
        public ICommand ShowFirstFormulViewButtonCommand { get; }
        public ICommand ShowCalculateButtonCommand { get; }
        #endregion
    }
}
