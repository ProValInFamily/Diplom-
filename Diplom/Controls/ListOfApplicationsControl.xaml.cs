using Diplom.Model;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для ListOfApplicationsControl.xaml
    /// </summary>
    public partial class ListOfApplicationsControl : UserControl
    {
        public ListOfApplicationsControl()
        {
            InitializeComponent();
            data_show();
        }

        #region Variables
        private bool _isCreate = false;
        private bool _isUpdate = false;
        private List<ApplicationModel> _applicationsList = new List<ApplicationModel>();
        private int _currentIndex;
        #endregion

        private void data_show()
        {
            try
            {
                    using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                    {
                            connection.Open();
                            var SelectCommand = connection.CreateCommand();
                            SelectCommand.CommandText = "SELECT * FROM Applications";

                            using (var reader = SelectCommand.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    var data = new ApplicationModel
                                    {
                                        Id = reader.GetGuid(0),
                                        FIO = reader.GetString(1),
                                        Email = reader.GetString(2),
                                        Date = reader.GetString(3),
                                        Phone = reader.GetString(4),
                                        Info = reader.GetString(5)
                                    };
                                    IdText.Text = data.Id.ToString();
                                    FIOText.Text = data.FIO.ToString();
                                    EmailText.Text = data.Email.ToString();
                                    DateText.Text = data.Date.ToString();
                                    PhoneText.Text = data.Phone.ToString();
                                    InfoText.Text = data.Info.ToString();

                                    _applicationsList.Add
                                        (new ApplicationModel
                                        {
                                            Id = reader.GetGuid(0),
                                            FIO = reader.GetString(1),
                                            Email = reader.GetString(2),
                                            Date = reader.GetString(3),
                                            Phone = reader.GetString(4),
                                            Info = reader.GetString(5)
                                        }
                                        );
                                }
                            }
                            if (_applicationsList.Count > 0)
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

        #region ButtonCommand

        #region Кнопки Листания

        private void PrevContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex--;
            if (_currentIndex <= 0)
            {
                _currentIndex = _applicationsList.Count;
            }
            if (_currentIndex <= _applicationsList.Count)
            {

                var currentItem = _applicationsList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                FIOText.Text = currentItem.FIO.ToString();
                EmailText.Text = currentItem.Email.ToString();
                DateText.Text = currentItem.Date.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                InfoText.Text = currentItem.Info.ToString();
            }
        }

        private void NextContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex++;
            if (_currentIndex <= _applicationsList.Count)
            {

                var currentItem = _applicationsList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                FIOText.Text = currentItem.FIO.ToString();
                EmailText.Text = currentItem.Email.ToString();
                DateText.Text = currentItem.Date.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                InfoText.Text = currentItem.Info.ToString();
            }
            else
            {
                _currentIndex = 0;
            }

        }

        #endregion

        #region CSE button
        private void CreateButtonCommand(object sender, RoutedEventArgs e)
        {
            _isCreate = true;
            _isUpdate = false;
            FIOText.IsEnabled = true;
            DateText.IsEnabled = true;
            EmailText.IsEnabled = true;
            PhoneText.IsEnabled = true;
            InfoText.IsEnabled = true;
            calendarDisplay.IsEnabled = true;

            if (_isCreate == true)
            {
                IdText.Text = (Guid.NewGuid()).ToString();
                FIOText.Text = "";
                DateText.Text = "";
                EmailText.Text = "";
                PhoneText.Text = "";
                InfoText.Text = "";

                IsEnabled = true;
            }
            else 
            {
                MessageBox.Show("Вы уже создаёте новую запись");
            }
        }

        private void SaveButtonCommand(object sender, RoutedEventArgs e)
        {
            if (_isUpdate)
            {
                //(FIO, Email, Date, Phone, Info)
                //Сломалась плита йоооу и ещё пива нет в холодильнике. ПОЧЕМУ????

                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var UpdateCommand = connection.CreateCommand();
                    UpdateCommand.CommandText = "UPDATE Applications SET FIO = $FIO, Email = $Email, Date = $Date, Phone = $Phone, Info = $Info WHERE Id = $Id";
                 
                    string IDstring = IdText.Text;
                    string FIOstring = FIOText.Text;
                    string EMAILstring = EmailText.Text;
                    string DATEstring = DateText.Text;
                    string PHONEstring = PhoneText.Text;
                    string INFOstring = InfoText.Text;

                    try
                    {
                        UpdateCommand.Parameters.AddWithValue("$Id", IDstring);
                        UpdateCommand.Parameters.AddWithValue("$FIO", FIOstring);
                        UpdateCommand.Parameters.AddWithValue("$Email", EMAILstring);
                        UpdateCommand.Parameters.AddWithValue("$Date", DATEstring);
                        UpdateCommand.Parameters.AddWithValue("$Phone", PHONEstring);
                        UpdateCommand.Parameters.AddWithValue("$Info", INFOstring);
                        UpdateCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно обновлена");
                        FIOText.IsEnabled = false;
                        DateText.IsEnabled = false;
                        EmailText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        InfoText.IsEnabled = false;
                        calendarDisplay.IsEnabled = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

            }
            else if(_isCreate == true)
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var InsertCommand = connection.CreateCommand();
                    InsertCommand.CommandText = "INSERT INTO Applications(Id, FIO, Email, Date, Phone, Info) VALUES ($Id, $FIO, $Email, $Date, $Phone, $Info)";

                    string IDstring = Guid.NewGuid().ToString();
                    string FIOstring = FIOText.Text;
                    string EMAILstring = EmailText.Text;
                    string DATEstring = DateText.Text;
                    string PHONEstring = PhoneText.Text;
                    string INFOstring = InfoText.Text;

                    try
                    {
                        InsertCommand.Parameters.AddWithValue("$Id", IDstring);
                        InsertCommand.Parameters.AddWithValue("$FIO", FIOstring);
                        InsertCommand.Parameters.AddWithValue("$Email", EMAILstring);
                        InsertCommand.Parameters.AddWithValue("$Date", DATEstring);
                        InsertCommand.Parameters.AddWithValue("$Phone", PHONEstring);
                        InsertCommand.Parameters.AddWithValue("$Info", INFOstring);
                        InsertCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно добавлена");
                        FIOText.IsEnabled = false;
                        DateText.IsEnabled = false;
                        EmailText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        InfoText.IsEnabled = false;
                        calendarDisplay.IsEnabled = false;
                        data_show(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

            }
        }

        private void EditorButtonCommand(object sender, RoutedEventArgs e)
        {
            _isUpdate = !_isUpdate; 
            FIOText.IsEnabled = true;
            DateText.IsEnabled = true;
            EmailText.IsEnabled = true;
            PhoneText.IsEnabled = true;
            InfoText.IsEnabled = true;
            calendarDisplay.IsEnabled = true;
        }


        #endregion

        #endregion

        private void CalendarVisibleClick(object sender, RoutedEventArgs e)
        {
            CalendarPopup.IsOpen = true;
        }

        private void Calendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Calendar.SelectedDate.HasValue)
            {
                DateTime dateTime = Calendar.SelectedDate.Value;
                DateText.Text = dateTime.ToString("dd.MM.yyyy");
                CalendarPopup.IsOpen = false;
            }
        }
    }
}
