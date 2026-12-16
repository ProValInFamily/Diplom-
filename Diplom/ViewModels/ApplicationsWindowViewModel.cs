using Diplom.Base;
using Diplom.Controls;
using Diplom.Infrastructures;
using Diplom.Models.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Diplom.ViewModels
{
    public class ApplicationsWindowViewModel : WindowBaseViewModel
    {
        #region Variables
        bool _applicationsMenuPage;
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
       

        public ApplicationsWindowViewModel()
        {
            ShowApplicationButtonCommand = new RelayCommand(ShowApplicationButtom);
            ShowListOfApplicationsViewButtonCommand = new RelayCommand(ShowListOfApplicationsButtom);
            ShowListOfEmployeesViewButtonCommand = new RelayCommand(ShowListOfEmployeesButtom);
            ShowListOfClientsViewButtonCommand = new RelayCommand(ShowListOfClientsButtom);
            ShowListOfExistsViewButtonCommand = new RelayCommand(ShowListOfExistsViewButtom);
            ShowListOfBrifadesViewButtonCommand = new RelayCommand(ShowListOfBrifadesViewButtom);
        }

        private void ShowListOfBrifadesViewButtom(object obj)
        {
            ContentControlView = new ListOfBrigadesControl();
        }

        private void ShowListOfExistsViewButtom(object obj)
        {
            ContentControlView = new ListOfExitsControl();
        }

        private void ShowApplicationButtom(object obj) => ApplicationsMenuShow = !ApplicationsMenuShow;

        private void ShowListOfApplicationsButtom(object obj) 
        {
            ContentControlView = new ListOfApplicationsControl();
        }

        private void ShowListOfEmployeesButtom(object obj)
        {
            ContentControlView = new ListOfEmployeesControl(); 
        }

        private void ShowListOfClientsButtom(object obj)
        {
            ContentControlView = new ListOfClientsControl();
        }



        public bool ApplicationsMenuShow
        {
            get { return _applicationsMenuPage; }
            set
            {
                _applicationsMenuPage = value;
                OnPropertyChanged(nameof(ApplicationsMenuShow));
            }
        }


        #region ButtonCommand
        public ICommand ShowListOfApplicationsViewButtonCommand { get; }
        public ICommand ShowListOfEmployeesViewButtonCommand { get; }
        public ICommand ShowListOfClientsViewButtonCommand { get; }
        public ICommand ShowApplicationButtonCommand { get; }
        public ICommand ShowListOfExistsViewButtonCommand { get; }
        public ICommand ShowListOfBrifadesViewButtonCommand { get; }
        #endregion

    }
}
