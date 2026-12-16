using Diplom.Model;
using Diplom.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для ListOfExitsControl.xaml
    /// </summary>
    public partial class ListOfExitsControl : UserControl
    {
        private bool _isCreate = false;
        private bool _isUpdate = false;
        private int _currentIndex;
        
        public List<string> EmployeesList { get; set; }

        private List<string> Brigades { get; set; }
        public List<string> Applications { get; set; }
        public List<ExitsModel> _exitsList { get; set; }

        public ListOfExitsControl()
        {
            InitializeComponent();
            EmployeesList = new List<string>();
            Applications = new List<string>();
            Brigades = new List<string>();
            _exitsList = new List<ExitsModel>();
            BrigadeComboBoxListBoxIDText.ItemsSource = Brigades;
            applicationComboBoxListBoxIDText.ItemsSource = Applications;

            data_show();
        }

        private void data_show()
        {
            try
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var SelectCommandEmployees = connection.CreateCommand();
                    SelectCommandEmployees.CommandText = "SELECT Id, FIO FROM Employees";
                    using (var reader = SelectCommandEmployees.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new EmployeesModel
                            {
                                Id = reader.GetGuid(0),
                                FIO = reader.GetString(1)
                            };
                            EmployeesList.Add(data.Id.ToString() + " " + data.FIO.ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            try
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var SelectCommandApplications = connection.CreateCommand();
                    SelectCommandApplications.CommandText = "SELECT Id, FIO FROM Applications";

                    using (var reader = SelectCommandApplications.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new ApplicationModel
                            {
                                Id = reader.GetGuid(0),
                                FIO = reader.GetString(1)
                            };
                            Applications.Add(data.Id.ToString() + " " + data.FIO.ToString());
                        }
                    }
                    if (Applications.Count > 0)
                    {
                        _currentIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            try
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var SelectCommandBrigades = connection.CreateCommand();
                    SelectCommandBrigades.CommandText = "SELECT Id FROM Brigades";

                    using (var reader = SelectCommandBrigades.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new BrigadeModel
                            {
                                Id = reader.GetGuid(0)
                            };
                            Brigades.Add(data.Id.ToString());
                        }

                    }
                    if (Brigades.Count > 0)
                    {
                        _currentIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            try
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var SelectCommandExists = connection.CreateCommand();
                    SelectCommandExists.CommandText = "SELECT * FROM Exits";
                    SelectCommandExists.Parameters.AddWithValue("@Id", IdText);

                    using (var reader = SelectCommandExists.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new ExitsModel
                            {
                                Id = reader.GetGuid(0),
                                BrigadeId = reader.GetString(1),
                                ApplicationId = reader.GetString(2),
                                Date = reader.GetString(3),
                                Address = reader.GetString(4),
                                Phone = reader.GetString(5),
                                Description = reader.GetString(6)
                            };

                            _exitsList.Add(data);
                            IdText.Text = data.Id.ToString();                            
                            BrigadeTextBlockIDText.Text = data.BrigadeId.ToString();
                            applicationTextBlockIDText.Text = data.ApplicationId.ToString();                     
                            DepartureDateText.Text = data.Date;
                            WorkAdreesText.Text = data.Address.ToString();
                            PhoneText.Text = data.Phone.ToString();
                            DescriptionText.Text = data.Description.ToString();

                           
                        }
                    }
                    if (_exitsList.Count > 0)
                    {
                        _currentIndex = 0;
                    }

                    
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

   

        #region Calendar
        private void CalendarVisibleClick(object sender, RoutedEventArgs e)
        {
            CalendarPopup.IsOpen = true;
        }

        private void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Calendar.SelectedDate.HasValue)
            {
                DateTime dateTime = Calendar.SelectedDate.Value;
                DepartureDateText.Text = dateTime.ToString("dd.MM.yyyy");
                CalendarPopup.IsOpen = false;
            }
        }

        #endregion

        #region Кнопки листания
        private void PrevContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex--;
            if (_currentIndex <= 0)
            {
                _currentIndex = _exitsList.Count;
            }
            if (_currentIndex <= _exitsList.Count)
            {
                var currentItem = _exitsList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                BrigadeTextBlockIDText.Text = currentItem.BrigadeId.ToString();
                applicationTextBlockIDText.Text = currentItem.ApplicationId.ToString();
                DepartureDateText.Text = currentItem.Date.ToString();
                WorkAdreesText.Text = currentItem.Address.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                DescriptionText.Text = currentItem.Description.ToString();
            }
            
        }

        private void NextContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex++;
            if (_currentIndex == _exitsList.Count )
            {
                _currentIndex = 0;
            }
            
                var currentItem = _exitsList[_currentIndex];
                IdText.Text = currentItem.Id.ToString();
                BrigadeTextBlockIDText.Text = currentItem.BrigadeId.ToString();
                applicationTextBlockIDText.Text = currentItem.ApplicationId.ToString();
                DepartureDateText.Text = currentItem.Date.ToString();
                WorkAdreesText.Text = currentItem.Address.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                DescriptionText.Text = currentItem.Description.ToString();          
            
        }
        #endregion

        #region CES
        private void CreateButtonCommand(object sender, RoutedEventArgs e)
        {
            _isCreate = true;
            _isUpdate = false;
            IdText.Text = Guid.NewGuid().ToString();

            BrigadeTextBlockIDText.Visibility = Visibility.Collapsed;
            BrigadeTextBlockIDText.IsEnabled = false;
            BrigadeComboBoxListBoxIDText.Text = "";
            BrigadeComboBoxListBoxIDText.IsEnabled = true;
            applicationTextBlockIDText.Visibility = Visibility.Collapsed;
            applicationComboBoxListBoxIDText.Text = "";
            applicationComboBoxListBoxIDText.IsEnabled = true;
            DepartureDateText.Text = "";
            DepartureDateText.IsEnabled = true;
            calendarDisplay.IsEnabled = true;
            WorkAdreesText.Text = "";
            WorkAdreesText.IsEnabled = true;
            PhoneText.Text = "";
            PhoneText.IsEnabled = true;
            DescriptionText.Text = "";
            DescriptionText.IsEnabled = true;
        }

        private void EditorButtonCommand(object sender, RoutedEventArgs e)
        {
            _isUpdate = true;
            _isCreate = false;
            BrigadeComboBoxListBoxIDText.IsEnabled = true;
            applicationComboBoxListBoxIDText.IsEnabled = true;
            DepartureDateText.IsEnabled = true;
            calendarDisplay.IsEnabled = true;
            WorkAdreesText.IsEnabled = true;
            PhoneText.IsEnabled = true;
            DescriptionText.IsEnabled = true;
        }

        private void SaveButtonCommand(object sender, RoutedEventArgs e)
        {
            if (_isUpdate == true)
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var UpdateCommand = connection.CreateCommand();
                    UpdateCommand.CommandText = "UPDATE Exits SET BrigadeId = $BrigadeId, ApplicationId = $ApplicationId, Date = $Date, Address = $Address, Phone = $Phone, Description = $Description WHERE Id = $Id";
                    string Idstring = IdText.Text;
                    try
                    {
                        UpdateCommand.Parameters.AddWithValue("$Id", Idstring);
                        string BrigadeIdString = BrigadeTextBlockIDText.Text.ToString();
                        UpdateCommand.Parameters.AddWithValue("$BrigadeId", BrigadeIdString);
                        string ApplicationIdString = applicationTextBlockIDText.Text.ToString();
                        UpdateCommand.Parameters.AddWithValue("$ApplicationId", ApplicationIdString);
                        string DepartureDateString = DepartureDateText.Text;
                        UpdateCommand.Parameters.AddWithValue("$Date", DepartureDateString);
                        string AddressString = WorkAdreesText.Text;
                        UpdateCommand.Parameters.AddWithValue("$Address", AddressString);
                        string PhoneString = PhoneText.Text;
                        UpdateCommand.Parameters.AddWithValue("$Phone", PhoneString);
                        string DescriptionString = DescriptionText.Text;
                        UpdateCommand.Parameters.AddWithValue("$Description", DescriptionString);
                        UpdateCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно обновлена");
                        BrigadeComboBoxListBoxIDText.IsEnabled = false;
                        applicationComboBoxListBoxIDText.IsEnabled = false;
                        calendarDisplay.IsEnabled = false;
                        DepartureDateText.IsEnabled = false;
                        WorkAdreesText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        DescriptionText.IsEnabled = false;
                        _isUpdate = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }

                }

            }
            else if (_isCreate == true)
            {          

                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var InsertCommand = connection.CreateCommand();
                    InsertCommand.CommandText = "INSERT INTO Exits(Id, BrigadeId, ApplicationId, Date, Address, Phone, Description) VALUES ($Id, $BrigadeId, $ApplicationId, $Date, $Address, $Phone, $Description)";

                    string IDstring = Guid.NewGuid().ToString();
                    string BrigadeIdString = BrigadeComboBoxListBoxIDText.SelectedValue.ToString(); ;
                    string ApplicationIdString = applicationComboBoxListBoxIDText.SelectedValue.ToString();
                    string DepartureDateString = DepartureDateText.Text;
                    string AddressString = WorkAdreesText.Text;
                    string PhoneString = PhoneText.Text;
                    string DescriptionString = DescriptionText.Text;

                    try
                    {
                        InsertCommand.Parameters.AddWithValue("$Id", IDstring);
                        InsertCommand.Parameters.AddWithValue("$BrigadeId", BrigadeIdString);
                        InsertCommand.Parameters.AddWithValue("$ApplicationId", ApplicationIdString);
                        InsertCommand.Parameters.AddWithValue("$Date", DepartureDateString);
                        InsertCommand.Parameters.AddWithValue("$Address", AddressString);
                        InsertCommand.Parameters.AddWithValue("$Phone", PhoneString);
                        InsertCommand.Parameters.AddWithValue("$Description", DescriptionString);
                        InsertCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно добавлена");
                        BrigadeComboBoxListBoxIDText.IsEnabled = false;
                        applicationComboBoxListBoxIDText.IsEnabled = false;
                        DepartureDateText.IsEnabled = false;
                        calendarDisplay.IsEnabled = false;
                        WorkAdreesText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        DescriptionText.IsEnabled = false;
                        _isCreate = false;
                        data_show();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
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
