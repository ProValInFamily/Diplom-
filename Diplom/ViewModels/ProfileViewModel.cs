using Diplom.Base;
using Diplom.Interface;
using Diplom.Model;
using Diplom.Model.Services;
using Diplom.Models;
using Diplom.Services;
using Microsoft.Data.Sqlite;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace Diplom.ViewModels
{
    public class ProfileViewModel : WindowBaseViewModel
    {
        #region Variables
        private readonly IDatabaseService _databaseService;
        private UserModel _currentUser;
        private string _name;
        private string _firstName;
        private string _email;
        private int _experience;
        private int _salary;
        private string _division;
        private string _numberPhone;
        private string _userId;
        private DateTime _dateOfEmployment;
        private List<Guid> IdUser = new List<Guid>();

        #endregion

        #region GetSet
        public UserModel CurrentUser
        {
            get => _currentUser; 
            set
            {
                _currentUser = value;
                OnPropertyChanged(nameof(CurrentUser));
            }
        }


        public string UserID
        {
            get => _userId;
            set
            {
                _userId = value;
                OnPropertyChanged(nameof(UserID));
            }
        }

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

        public DateTime DateOfEmployment
        {
            get => _dateOfEmployment;
            set
            {
                _dateOfEmployment = value;
                OnPropertyChanged(nameof(DateOfEmployment));
            }
        }

        #endregion

        public ProfileViewModel()
        {       
            //var profiles = _databaseService.GetProfile(UserID);
            //profiles.Name = Name;
            //profiles.Salary = Salary;
            //profiles.Salary = Salary;
            //profiles.Experience = Experience;
            //profiles.Email = Email;
            //profiles.Division = Division;
            //profiles.NumberPhone = NumberPhone;
            //profiles.DateOfEmployment = DateOfEmployment;


            
            //data_show();
        }      

        //private void data_show()
        //{
        //    try
        //    {
        //        using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
        //        {
        //            connection.Open();
        //            var SelectCommand = connection.CreateCommand();
        //            SelectCommand.CommandText = "SELECT * FROM Profiles WHERE UserId = @UserId";

        //            var userId = CacheManager.GetFromCache("UserId");
        //            if (userId != null)
        //            {
        //                var SelectUserCommad = connection.CreateCommand();
        //                SelectUserCommad.CommandText = "SELECT Id FROM Users";
        //                using (var userReader = SelectUserCommad.ExecuteReader())
        //                {
        //                    while (userReader.Read())
        //                    {
        //                        CurrentUser = new UserModel
        //                        {
        //                            Id = userReader.GetGuid(0)
        //                        };
        //                        IdUser.Add(CurrentUser.Id);
        //                    }

        //                }

        //                //здесь ошибка
        //                UserID = userId.ToString();
        //                SelectCommand.Parameters.AddWithValue("@UserId", UserID);
        //                using (var reader = SelectCommand.ExecuteReader())
        //                {
        //                    while (reader.Read())
        //                    {
        //                        var data = new ProfileModel
        //                        {
        //                            Id = reader.GetGuid(0),
        //                            Name = reader.GetString(1),
        //                            FirstName = reader.GetString(2),
        //                            Salary = reader.GetInt32(3),
        //                            Experience = reader.GetInt32(4),
        //                            Email = reader.GetString(5),
        //                            Division = reader.GetString(6),
        //                            NumberPhone = reader.GetString(7),
        //                            UserId = reader.GetGuid(8),
        //                            DateOfEmployment = reader.GetDateTime(9)
        //                        };

        //                        UserID = data.UserId.ToString();
        //                        _name = data.Name;
        //                        _firstName = data.FirstName;
        //                        _salary = data.Salary;
        //                        _experience = data.Experience;
        //                        _email = data.Email;
        //                        _division = data.Division;
        //                        _numberPhone = data.NumberPhone;
        //                        _dateOfEmployment = data.DateOfEmployment;
        //                    }
        //                }
        //            }
        //        }
        //    }

        

        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //}

        #region PropertyChanged
        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion
    }
}
