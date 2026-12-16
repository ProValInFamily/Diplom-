using Diplom.Base;
using Diplom.Infrastructures;
using Diplom.Models.Service;
using Diplom.View;
using Diplom.ViewModels;
using System;
using System.Windows.Input;

namespace Diplom.ViewModel
{
    public class UserWindowViewModel : WindowBaseViewModel
    {
        #region Variables
        private UserControlModel<BaseViewModel> _currentView;
        private bool _adminPage;
        private bool _menuPage;
        private DateTime _dateTimeNow;
        private string strDate;
        #endregion

        public UserWindowViewModel()
        {
            _dateTimeNow = DateTime.Now;
            strDate = _dateTimeNow.ToString();
            ShowMenuButtonCommand = new RelayCommand(ShowMenuButtom);
            //ShowProfilViewButtonCommand = new RelayCommand(ShowViewButton<UserWindowViewModel>);
            ShowProfilViewButtonCommand = new RelayCommand(ShowProfileViewButton);
            ShowFilesViewButtonCommand = new RelayCommand(ShowFilesViewButton);
            ShowAcceptsViewButtonCommand = new RelayCommand(ShowAcceptsViewButton);
            ShowCalculatesViewButtonCommand = new RelayCommand(ShowCalculatesViewButton);
            ShowApplicationsFormsViewButtonCommand = new RelayCommand(ShowApplicationsFormsViewButton);
        }

        #region Отображение страничек

        private void ShowApplicationsFormsViewButton(object obj)
        {
            WindowsService.Instance.ShowView<UserWindowViewModel, ApplicationsWindowViewModel>();
            //WindowsService.Instance.ShowFillingForms();
        }

        private void ShowCalculatesViewButton(object obj)
        {
            //WindowsService.Instance.ShowViewUser<CalculateWindowViewModel>();
            WindowsService.Instance.ShowView<UserWindowViewModel, CalculateWindowViewModel>();
        }

        private void ShowAcceptsViewButton(object obj)
        {
            WindowsService.Instance.ShowView<UserWindowViewModel, AcceptsWindowViewModel>();    
        }

        private void ShowFilesViewButton(object obj)
        {
            //WindowsService.Instance.ShowViewUser<FilesWindowViewModel>();
            WindowsService.Instance.ShowView<UserWindowViewModel, FilesWindowViewModel>();
        }

        private void ShowProfileViewButton(object obj)
        {
            //WindowsService.Instance.ShowViewUser<ProfileWindowViewModel>();
            WindowsService.Instance.ShowView<UserWindowViewModel, ProfileViewModel>();
        }

        private void ShowMenuButtom(object obj) => MenuShow = !MenuShow;
        #endregion

        #region GetSet
        public bool MenuShow
        {
            get { return _menuPage; }
            set
            {
                _menuPage = value;
                OnPropertyChanged(nameof(MenuShow));
            }
        }

        public string DateTimeNow
        { 
            get { return strDate; }
            set
            {
                strDate = value;
                OnPropertyChanged(nameof(DateTimeNow));
            }
        }
        #endregion

        #region ButtonCommand
        public ICommand ShowMenuButtonCommand { get; }
        public ICommand ShowProfilViewButtonCommand { get; }
        public ICommand ShowFilesViewButtonCommand { get; }
        public ICommand ShowAcceptsViewButtonCommand { get; }
        public ICommand ShowCalculatesViewButtonCommand { get; }
        public ICommand ShowApplicationsFormsViewButtonCommand { get; }
        #endregion
    }
}
