using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using Diplom.Models;
using Microsoft.Data.Sqlite;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для ListOfClientsControl.xaml
    /// </summary>
    public partial class ListOfClientsControl : UserControl
    {
        public ListOfClientsControl()
        {
            InitializeComponent();
            data_show();
            Regex phoneText = new Regex(@"^\+7\(\d{3}\)\d{3}-\d{2}-\d{2}$");
        }


        //для номера телефона сделать регулярное выражение 

        #region Variables
        private bool _isCreate = false;
        private bool _isUpdate = false;
        private List<ClientsModel> _clientsList = new List<ClientsModel>();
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
                    SelectCommand.CommandText = "SELECT * FROM Clients";

                    using (var reader = SelectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new ClientsModel
                            {
                                Id = reader.GetGuid(0),
                                FIO = reader.GetString(1),
                                Phone = reader.GetString(2),
                                Adress = reader.GetString(3)

                            };

                            IdText.Text = data.Id.ToString();
                            FIOText.Text = data.FIO.ToString();
                            PhoneText.Text = data.Phone.ToString();
                            AdressOfClientsText.Text = data.Adress.ToString();

                            _clientsList.Add
                                (new ClientsModel
                                {
                                    Id = reader.GetGuid(0),
                                    FIO = reader.GetString(1),
                                    Phone = reader.GetString(2),
                                    Adress =  reader.GetString(3)
                                });
                        }
                    }
                    if (_clientsList.Count > 0)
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

        #region CSE button
        private void CreateButtonCommand(object sender, RoutedEventArgs e)
        {
            _isCreate = true;
            _isUpdate = false;
            FIOText.IsEnabled = true;
            PhoneText.IsEnabled = true;
            AdressOfClientsText.IsEnabled = true;
            

            if (_isCreate == true)
            {
                IdText.Text = (Guid.NewGuid()).ToString();
                FIOText.Text = "";
                PhoneText.Text = "";
                AdressOfClientsText.Text = "";
                
                IsEnabled = true;
            }
            else
            {
                MessageBox.Show("Вы уже создаёте новую запись");
            }
        } //+

        private void EditorButtonCommand(object sender, RoutedEventArgs e)
        {
            _isUpdate = !_isUpdate;
            FIOText.IsEnabled = true;            
            PhoneText.IsEnabled = true;
            AdressOfClientsText.IsEnabled = true;
        } //+

        private void SaveButtonCommand(object sender, RoutedEventArgs e)
        {
            if (_isUpdate)
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var UpdateCommand = connection.CreateCommand();
                    UpdateCommand.CommandText = "UPDATE Clients SET FIO = $FIO, Phone = $Phone, Adress = $Adress WHERE Id = $Id";

                    string IDstring = IdText.Text;
                    string FIOstring = FIOText.Text;
                    string PHONEstring = PhoneText.Text;
                    string ADRESSstring = AdressOfClientsText.Text;

                    try
                    {
                        UpdateCommand.Parameters.AddWithValue("$Id", IDstring);
                        UpdateCommand.Parameters.AddWithValue("$FIO", FIOstring);
                        UpdateCommand.Parameters.AddWithValue("$Phone", PHONEstring);
                        UpdateCommand.Parameters.AddWithValue("$Adress", ADRESSstring);
                        UpdateCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно обновлена");
                        FIOText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        AdressOfClientsText.IsEnabled = false; 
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

                    InsertCommand.CommandText = "INSERT INTO Clients(Id, FIO, Phone, Adress) VALUES ($Id, $FIO, $Phone, $Adress)";

                    string IDstring = Guid.NewGuid().ToString();
                    string FIOstring = FIOText.Text;
                    string PHONEstring = PhoneText.Text;
                    string ADRESSstring = AdressOfClientsText.Text;


                    try
                    {
                        InsertCommand.Parameters.AddWithValue("$Id", IDstring);
                        InsertCommand.Parameters.AddWithValue("$FIO", FIOstring);
                        InsertCommand.Parameters.AddWithValue("$Phone", PHONEstring);
                        InsertCommand.Parameters.AddWithValue("$Adress", ADRESSstring);
                        InsertCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно добавлена");
                        FIOText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        AdressOfClientsText.IsEnabled= false;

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

      

        #region Кнопки листания
        private void PrevContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex--;
            if (_currentIndex <= 0)
            {
                _currentIndex = _clientsList.Count;
            }
            if (_currentIndex <= _clientsList.Count)
            {
                var currentItem = _clientsList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                FIOText.Text = currentItem.FIO.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                AdressOfClientsText.Text = currentItem.Adress.ToString();
            }
        }

        private void NextContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex++;
            if (_currentIndex <= _clientsList.Count)
            {
                var currentItem = _clientsList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                FIOText.Text = currentItem.FIO.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                AdressOfClientsText.Text = currentItem.Adress.ToString();
            }
            else
            {
                _currentIndex = 0;
            }
        }
        #endregion  

       
    }
}
