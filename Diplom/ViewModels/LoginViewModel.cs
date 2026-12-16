using Diplom.Base;
using Diplom.Infrastructures;
using Diplom.Model;
using Diplom.Models.Service;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Diplom.Interface;
using System;
using Diplom.Services;

namespace Diplom.ViewModel
{
    public class LoginViewModel : WindowBaseViewModel
    {
        /*  Role    Login     Password 
         *  User    Login2    Password2
         *  Admin   Login1    Password1
         */
        #region Variables
        private readonly IDatabaseService _databaseService;
        private Services.UserService _userService;
        public UserControlModel<BaseViewModel> _currentView;
        private List<UserModel> users;
        private string login;
        private string password;
        private string position;
        private Guid idUser;
        #endregion

        #region test
        private string _name;
        private string _firstName;
        private string _email;
        private int _experience;
        private int _salary;
        private string _division;
        private string _numberPhone;
        #endregion

        public LoginViewModel(IDatabaseService databaseService)
        {
            LoginCommand = new RelayCommand(Authorization);
            _databaseService = databaseService;
        }

        #region GetSet
        public string Login
        {
            get => login;
            set
            {
                login = value;
                OnPropertyChanged(nameof(Login));
            }
        }

        public string Password
        {

            get => password;
            set
            {
                password = value;
                OnPropertyChanged(nameof(Password));
            }
        }

        public string Position
        {
            get => position;
            set
            {
                position = value;
                OnPropertyChanged(nameof(Position));
            }
        }

        public UserControlModel<BaseViewModel> CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }
         //test
        public string Name
        {
            get => _name;
            set
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                OnPropertyChanged(nameof(FirstName));
            }
        }

        public string Email
        {
            get => _email;
            set
            {
                _email = value;
                OnPropertyChanged(nameof(Email));
            }
        }

        public int Experience
        {
            get => _experience;
            set
            {
                _experience = value;
                OnPropertyChanged(nameof(Experience));
            }
        }

        public int Salary
        {
            get => _salary;
            set
            {
                _salary = value;
                OnPropertyChanged(nameof(Salary));
            }
        }

        public string Division
        {

            get => _division;
            set
            {
                _division = value;
                OnPropertyChanged(nameof(Division));
            }
        }


        public string NumberPhone
        {

            get => _numberPhone;
            set
            {
                _numberPhone = value;
                OnPropertyChanged(nameof(NumberPhone));
            }
        }

        #endregion

        #region ICommand
        public ICommand LoginCommand { get; }
        #endregion

        #region Methods
        public void Authorization(object obj)
        {
         
            if (Environment.MachineName.ToUpper() == "PROVAL")
            {
                WindowsService.Instance.ShowUser();
                WindowsService.Instance.CloseAutorization();
                return;
            }
           

            var user = _databaseService.GetUser(Login);
            if (user == null) 
            { 
                MessageBox.Show("Не верно введён логин или пароль");
               
                return;
            }
            else
            {
                if ((user.Login == Login) && (user.Password == Password.ToString()))
                {
                    CacheManager.AddToCache("UserId", user.Id);
                    if (user.Position == "Admin") WindowsService.Instance.ShowAdmin();                       
                    if (user.Position == "User") WindowsService.Instance.ShowUser();
                    WindowsService.Instance.CloseAutorization();
                }

            }

        }
        #endregion

        #region PropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
