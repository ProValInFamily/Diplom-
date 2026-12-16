using Diplom.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для ListOfBrigadesControl.xaml
    /// </summary>
    public partial class ListOfBrigadesControl : UserControl
    {
        public event EventHandler ValueChanged;

        //перепроверь чё там по выводу данных и сохранению с бд не соответсвие жосткое

        public List<string> EmployeesList { get; set; }
        public List<BrigadeModel> Brigades { get; set; }
        private int _currentIndex;
        private bool _isCreate = false;
        private bool _isUpdate = false;
        private Guid id;
        int _numberBrigades = 0;

        #region IsChecked отвечает за сотрудника
        bool IsChecked1;
        bool IsChecked2;
        bool IsChecked3;
        bool IsChecked4;
        bool IsChecked5;
        bool IsChecked6;
        bool IsChecked7;
        bool IsChecked8;
        bool IsChecked9;
        bool IsChecked10;
        #endregion
        #region IsEmployees
        int IsEmployees1;
        int IsEmployees2;
        int IsEmployees3;
        int IsEmployees4;
        int IsEmployees5;
        int IsEmployees6;
        int IsEmployees7;
        int IsEmployees8;
        int IsEmployees9;
        int IsEmployees10;
        #endregion

        public void unChekedAll()
        {
            CheckBoxCustom1.IsChecked = false;
            CheckBoxCustom2.IsChecked = false;
            CheckBoxCustom3.IsChecked = false;
            CheckBoxCustom4.IsChecked = false;
            CheckBoxCustom5.IsChecked = false;
            CheckBoxCustom6.IsChecked = false;
            CheckBoxCustom7.IsChecked = false;
            CheckBoxCustom8.IsChecked = false;
            CheckBoxCustom9.IsChecked = false;
            CheckBoxCustom10.IsChecked = false;

            CheckBoxList1.IsChecked = false;
            CheckBoxList2.IsChecked = false;
            CheckBoxList3.IsChecked = false;
            CheckBoxList4.IsChecked = false;
            CheckBoxList5.IsChecked = false;
            CheckBoxList6.IsChecked = false;
            CheckBoxList7.IsChecked = false;
            CheckBoxList8.IsChecked = false;
            CheckBoxList9.IsChecked = false;
            CheckBoxList10.IsChecked = false;
        }

        public ListOfBrigadesControl()
        {
            InitializeComponent();
            Brigades = new List<BrigadeModel>();
            EmployeesList = new List<string>();
            data_show();
            unChekedAll();
            ComboBoxListBoxEmployees1.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees2.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees3.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees4.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees5.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees6.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees7.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees8.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees9.ItemsSource = EmployeesList;
            ComboBoxListBoxEmployees10.ItemsSource = EmployeesList;
            
        }

        private void data_show()
        {
            try
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var SelectCommand = connection.CreateCommand();
                    SelectCommand.CommandText = "SELECT FIO FROM Employees";
                    using (var reader = SelectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new EmployeesModel
                            {
                                FIO = reader.GetString(0)
                            };

                            EmployeesList.Add(data.FIO);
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
                    var SelectCommand = connection.CreateCommand();
                    SelectCommand.CommandText = "SELECT Id, FirstFIO, IsEmployees1, SecondFIO, IsEmployees2, ThirdFIO, IsEmployees3, FourthFIO, IsEmployees4, FifthFIO, IsEmployees5, SixhFIO, IsEmployees6, SeventhFIO, IsEmployees7, EigthFIO, IsEmployees8, NinthFIO, IsEmployees9, TenthFIO, IsEmployees10 FROM Brigades";
                    SelectCommand.Parameters.AddWithValue("@Id", id);
                    using (var reader = SelectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new BrigadeModel
                            {
                                Id = reader.GetGuid(0),
                                FirstFIO = reader.GetString(1),
                                IsEmployees1 = reader.GetInt32(2),
                                SecondFIO = reader.GetString(3),
                                IsEmployees2 = reader.GetInt32(4),
                                ThirdFIO = reader.GetString(5),
                                IsEmployees3 = reader.GetInt32(6),
                                FourthFIO = reader.GetString(7),
                                IsEmployees4 = reader.GetInt32(8),
                                FifthFIO = reader.GetString(9),
                                IsEmployees5 = reader.GetInt32(10),
                                SixhFIO = reader.GetString(11),
                                IsEmployees6 = reader.GetInt32(12),
                                SeventhFIO = reader.GetString(13),
                                IsEmployees7 = reader.GetInt32(14),
                                EigthFIO = reader.GetString(15),
                                IsEmployees8 = reader.GetInt32(16),
                                NinthFIO = reader.GetString(17),
                                IsEmployees9 = reader.GetInt32(18),
                                TenthFIO = reader.GetString(19),
                                IsEmployees10 = reader.GetInt32(20)
                            };

                            Brigades.Add
                               (new BrigadeModel
                               {
                                   Id = reader.GetGuid(0),
                                   FirstFIO = reader.GetString(1),
                                   IsEmployees1 = reader.GetInt32(2),
                                   SecondFIO = reader.GetString(3),
                                   IsEmployees2 = reader.GetInt32(4),
                                   ThirdFIO = reader.GetString(5),
                                   IsEmployees3 = reader.GetInt32(6),
                                   FourthFIO = reader.GetString(7),
                                   IsEmployees4 = reader.GetInt32(8),
                                   FifthFIO = reader.GetString(9),
                                   IsEmployees5 = reader.GetInt32(10),
                                   SixhFIO = reader.GetString(11),
                                   IsEmployees6 = reader.GetInt32(12),
                                   SeventhFIO = reader.GetString(13),
                                   IsEmployees7 = reader.GetInt32(14),
                                   EigthFIO = reader.GetString(15),
                                   IsEmployees8 = reader.GetInt32(16),
                                   NinthFIO = reader.GetString(17),
                                   IsEmployees9 = reader.GetInt32(18),
                                   TenthFIO = reader.GetString(19),
                                   IsEmployees10 = reader.GetInt32(20)
                               }
                               );


                            NumberBrigades.Text = Brigades[_numberBrigades].Id.ToString();
                            
                            if (Brigades[_numberBrigades].IsEmployees1 == 1)
                            {
                                ComboBoxListBoxEmployees1.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees1.SelectedValue = Brigades[_numberBrigades].FirstFIO.ToString();
                                TextBoxListBoxEmployees1.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees1.Text = Brigades[_numberBrigades].FirstFIO.ToString();
                                TextBoxCustomName1.Text = "";
                                CheckBoxList1.IsChecked = true;
                                CheckBoxCustom1.IsChecked = false;
                            }
                            else
                            {
                                TextBoxCustomName1.Text = Brigades[_numberBrigades].FirstFIO.ToString();
                                ComboBoxListBoxEmployees1.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees1.IsEnabled =false;
                                TextBoxListBoxEmployees1.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees1.SelectedItem = null;
                                CheckBoxCustom1.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees2 == 1)
                            {
                                ComboBoxListBoxEmployees2.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees2.SelectedValue = Brigades[_numberBrigades].SecondFIO.ToString();
                                TextBoxListBoxEmployees2.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees2.Text = Brigades[_numberBrigades].SecondFIO.ToString(); 
                                TextBoxCustomName2.Text = "";
                                CheckBoxList2.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName2.Text = Brigades[_numberBrigades].SecondFIO.ToString();
                                ComboBoxListBoxEmployees2.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees2.IsEnabled = false;
                                TextBoxListBoxEmployees2.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees2.SelectedItem = null;
                                CheckBoxCustom2.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees3 == 1)
                            {
                                ComboBoxListBoxEmployees3.SelectedValue = Brigades[_numberBrigades].ThirdFIO.ToString();
                                ComboBoxListBoxEmployees3.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees3.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees3.Text = Brigades[_numberBrigades].ThirdFIO.ToString();
                                TextBoxCustomName3.Text = "";
                                CheckBoxList3.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName3.Text = Brigades[_numberBrigades].ThirdFIO.ToString();
                                ComboBoxListBoxEmployees3.Visibility = Visibility.Visible;                               
                                ComboBoxListBoxEmployees3.IsEnabled = false;
                                TextBoxListBoxEmployees3.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees3.SelectedItem = null;
                                CheckBoxCustom3.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees4 == 1)
                            {
                                ComboBoxListBoxEmployees4.SelectedValue = Brigades[_numberBrigades].FourthFIO.ToString();
                                ComboBoxListBoxEmployees4.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees4.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees4.Text = Brigades[_numberBrigades].FourthFIO.ToString(); 
                                TextBoxCustomName4.Text = "";
                                CheckBoxList4.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName4.Text = Brigades[_numberBrigades].FourthFIO.ToString();
                                ComboBoxListBoxEmployees4.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees4.IsEnabled = false;
                                TextBoxListBoxEmployees4.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees4.SelectedItem = null;
                                CheckBoxCustom4.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees5 == 1)
                            {
                                ComboBoxListBoxEmployees5.SelectedValue = Brigades[_numberBrigades].FifthFIO.ToString();
                                ComboBoxListBoxEmployees5.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees5.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees5.Text = Brigades[_numberBrigades].FifthFIO.ToString();
                                TextBoxCustomName5.Text = "";
                                CheckBoxList5.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName5.Text = Brigades[_numberBrigades].FifthFIO.ToString();
                                ComboBoxListBoxEmployees5.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees5.IsEnabled = false;
                                TextBoxListBoxEmployees5.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees5.SelectedItem = null;
                                CheckBoxCustom5.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees6 == 1)
                            {
                                ComboBoxListBoxEmployees6.SelectedValue = Brigades[_numberBrigades].SixhFIO.ToString();
                                ComboBoxListBoxEmployees6.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees6.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees6.Text = Brigades[_numberBrigades].SixhFIO.ToString();
                                TextBoxCustomName6.Text = "";
                                CheckBoxList6.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName6.Text = Brigades[_numberBrigades].SixhFIO.ToString();
                                ComboBoxListBoxEmployees6.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees6.IsEnabled = false;
                                TextBoxListBoxEmployees6.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees6.SelectedItem = null;
                                CheckBoxCustom6.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees7 == 1)
                            {
                                ComboBoxListBoxEmployees7.SelectedValue = Brigades[_numberBrigades].SeventhFIO.ToString();
                                ComboBoxListBoxEmployees7.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees7.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees7.Text = Brigades[_numberBrigades].SeventhFIO.ToString();
                                TextBoxCustomName7.Text = "";
                                CheckBoxList7.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName7.Text = Brigades[_numberBrigades].SeventhFIO.ToString();
                                ComboBoxListBoxEmployees7.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees7.IsEnabled = false;
                                TextBoxListBoxEmployees7.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees7.SelectedItem = null;
                                CheckBoxCustom7.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees8 == 1)
                            {
                                ComboBoxListBoxEmployees8.SelectedValue = Brigades[_numberBrigades].EigthFIO.ToString();
                                ComboBoxListBoxEmployees8.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees8.Visibility = Visibility.Visible;
                                TextBoxCustomName8.Text = "";
                                CheckBoxList8.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName8.Text = Brigades[_numberBrigades].EigthFIO.ToString();
                                ComboBoxListBoxEmployees8.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees8.IsEnabled = false;
                                TextBoxListBoxEmployees8.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees8.SelectedItem = null;
                                CheckBoxCustom8.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees9 == 1)
                            {
                                ComboBoxListBoxEmployees9.SelectedValue = Brigades[_numberBrigades].NinthFIO.ToString();
                                ComboBoxListBoxEmployees9.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees9.Visibility = Visibility.Visible;
                                TextBoxCustomName9.Text = "";
                                CheckBoxList9.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName9.Text = Brigades[_numberBrigades].NinthFIO.ToString();
                                ComboBoxListBoxEmployees9.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees9.IsEnabled = false;
                                TextBoxListBoxEmployees9.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees9.SelectedItem = null;
                                CheckBoxCustom9.IsChecked = true;
                            }

                            if (Brigades[_numberBrigades].IsEmployees10 == 1)
                            {
                                ComboBoxListBoxEmployees10.SelectedValue = Brigades[_numberBrigades].TenthFIO.ToString();
                                ComboBoxListBoxEmployees10.Visibility = Visibility.Visible;
                                TextBoxListBoxEmployees8.Visibility = Visibility.Visible;
                                TextBoxCustomName10.Text = "";
                                CheckBoxList10.IsChecked = true;
                            }
                            else
                            {
                                TextBoxCustomName10.Text = Brigades[_numberBrigades].TenthFIO.ToString();
                                ComboBoxListBoxEmployees10.Visibility = Visibility.Visible;
                                ComboBoxListBoxEmployees10.IsEnabled = false;
                                TextBoxListBoxEmployees10.Visibility = Visibility.Hidden;
                                ComboBoxListBoxEmployees10.SelectedItem = null;
                                CheckBoxCustom10.IsChecked = true;
                            }

                           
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
        }

        #region Кнопки листания
        private void PrevContentCommand(object sender, RoutedEventArgs e)
        {
            _numberBrigades--;
            if (_numberBrigades < 0)
            {
                _numberBrigades = Brigades.Count - 1;
            }
            if (_numberBrigades <= Brigades.Count)
            {
                //var currentItem = Brigades[_numberBrigades - 1];
                NumberBrigades.Text = Brigades[_numberBrigades].Id.ToString();
                if (Brigades[_numberBrigades].IsEmployees1 == 1)
                {
                    TextBoxListBoxEmployees1.Text = Brigades[_numberBrigades].FirstFIO.ToString();
                    ComboBoxListBoxEmployees1.SelectedValue = Brigades[_numberBrigades].FirstFIO.ToString();
                    TextBoxCustomName1.Text = "";
                }
                else
                {
                    TextBoxCustomName1.Text = Brigades[_numberBrigades].FirstFIO.ToString();
                    ComboBoxListBoxEmployees1.IsEnabled = false;
                    ComboBoxListBoxEmployees1.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees2 == 1)
                {
                    TextBoxListBoxEmployees2.Text = Brigades[_numberBrigades].SecondFIO.ToString();
                    ComboBoxListBoxEmployees2.SelectedValue = Brigades[_numberBrigades].SecondFIO.ToString();
                    TextBoxCustomName2.Text = "";
                }
                else
                {
                    TextBoxCustomName2.Text = Brigades[_numberBrigades].SecondFIO.ToString();
                    ComboBoxListBoxEmployees2.IsEnabled = false;
                    ComboBoxListBoxEmployees2.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees3 == 1)
                {
                    TextBoxListBoxEmployees3.Text = Brigades[_numberBrigades].ThirdFIO.ToString();
                    ComboBoxListBoxEmployees3.SelectedValue = Brigades[_numberBrigades].ThirdFIO.ToString();
                    TextBoxCustomName3.Text = "";
                }
                else
                {
                    TextBoxCustomName3.Text = Brigades[_numberBrigades].ThirdFIO.ToString();
                    ComboBoxListBoxEmployees3.IsEnabled = false;
                    ComboBoxListBoxEmployees3.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees4 == 1)
                {
                    TextBoxListBoxEmployees4.Text = Brigades[_numberBrigades].FourthFIO.ToString();
                    ComboBoxListBoxEmployees4.SelectedValue = Brigades[_numberBrigades].FourthFIO.ToString();
                    TextBoxCustomName4.Text = "";
                }
                else
                {
                    TextBoxCustomName4.Text = Brigades[_numberBrigades].FourthFIO.ToString();
                    ComboBoxListBoxEmployees4.IsEnabled = false;
                    ComboBoxListBoxEmployees4.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees5 == 1)
                {
                    TextBoxListBoxEmployees5.Text = Brigades[_numberBrigades].FifthFIO.ToString();
                    ComboBoxListBoxEmployees5.SelectedValue = Brigades[_numberBrigades].FifthFIO.ToString();
                    TextBoxCustomName5.Text = "";
                }
                else
                {
                    TextBoxCustomName5.Text = Brigades[_numberBrigades].FifthFIO.ToString();
                    ComboBoxListBoxEmployees5.IsEnabled = false;
                    ComboBoxListBoxEmployees5.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees6 == 1)
                {
                    TextBoxListBoxEmployees6.Text = Brigades[_numberBrigades].SixhFIO.ToString();
                    ComboBoxListBoxEmployees6.SelectedValue = Brigades[_numberBrigades].SixhFIO.ToString();
                    TextBoxCustomName6.Text = "";
                }
                else
                {
                    TextBoxCustomName6.Text = Brigades[_numberBrigades].SixhFIO.ToString();
                    ComboBoxListBoxEmployees6.IsEnabled = false;
                    ComboBoxListBoxEmployees6.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees7 == 1)
                {
                    TextBoxListBoxEmployees7.Text = Brigades[_numberBrigades].SeventhFIO.ToString();
                    ComboBoxListBoxEmployees7.SelectedValue = Brigades[_numberBrigades].SeventhFIO.ToString();
                    TextBoxCustomName7.Text = "";
                }
                else
                {
                    TextBoxCustomName7.Text = Brigades[_numberBrigades].SeventhFIO.ToString();
                    ComboBoxListBoxEmployees7.IsEnabled = false;
                    ComboBoxListBoxEmployees7.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees8 == 1)
                {
                    TextBoxListBoxEmployees8.Text = Brigades[_numberBrigades].EigthFIO.ToString();
                    ComboBoxListBoxEmployees8.SelectedValue = Brigades[_numberBrigades].EigthFIO.ToString();
                    TextBoxCustomName8.Text = "";
                }
                else
                {
                    TextBoxCustomName8.Text = Brigades[_numberBrigades].EigthFIO.ToString();
                    ComboBoxListBoxEmployees8.IsEnabled = false;
                    ComboBoxListBoxEmployees8.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees9 == 1)
                {
                    TextBoxListBoxEmployees9.Text = Brigades[_numberBrigades].NinthFIO.ToString();
                    ComboBoxListBoxEmployees9.SelectedValue = Brigades[_numberBrigades].NinthFIO.ToString();
                    TextBoxCustomName9.Text = "";
                }
                else
                {
                    TextBoxCustomName9.Text = Brigades[_numberBrigades].NinthFIO.ToString();
                    ComboBoxListBoxEmployees9.IsEnabled = false;
                    ComboBoxListBoxEmployees9.SelectedItem = null;
                }

                if (Brigades[_numberBrigades].IsEmployees10 == 1)
                {
                    TextBoxListBoxEmployees10.Text = Brigades[_numberBrigades].TenthFIO.ToString();
                    ComboBoxListBoxEmployees10.SelectedValue = Brigades[_numberBrigades].TenthFIO.ToString();
                    TextBoxCustomName10.Text = "";
                }
                else
                {
                    TextBoxCustomName10.Text = Brigades[_numberBrigades].TenthFIO.ToString();
                    ComboBoxListBoxEmployees10.IsEnabled = false;
                    ComboBoxListBoxEmployees10.SelectedItem = null;
                }
            }
            else if (_currentIndex < 0)
            {
                _currentIndex = Brigades.Count - 1;
            }
        }

        private void NextContentCommand(object sender, RoutedEventArgs e)
        {
            _numberBrigades++;

            if (_numberBrigades == Brigades.Count)
            {
                _numberBrigades = 0;
            }

            NumberBrigades.Text = Brigades[_numberBrigades].Id.ToString();

            if (Brigades[_numberBrigades].IsEmployees1 == 1)
            {
                ComboBoxListBoxEmployees1.SelectedValue = Brigades[_numberBrigades].FirstFIO.ToString();
                TextBoxCustomName1.Text = "";
            }
            else
            {
                TextBoxCustomName1.Text = Brigades[_numberBrigades].FirstFIO.ToString();
                ComboBoxListBoxEmployees1.IsEnabled = false;
                ComboBoxListBoxEmployees1.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees2 == 1)
            {
                ComboBoxListBoxEmployees2.SelectedValue = Brigades[_numberBrigades].SecondFIO.ToString();
                TextBoxCustomName2.Text = "";
            }
            else
            {
                TextBoxCustomName2.Text = Brigades[_numberBrigades].SecondFIO.ToString();
                ComboBoxListBoxEmployees2.IsEnabled = false;
                ComboBoxListBoxEmployees2.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees3 == 1)
            {
                ComboBoxListBoxEmployees3.SelectedValue = Brigades[_numberBrigades].ThirdFIO.ToString();
                TextBoxCustomName3.Text = "";
            }
            else
            {
                TextBoxCustomName3.Text = Brigades[_numberBrigades].ThirdFIO.ToString();
                ComboBoxListBoxEmployees3.IsEnabled = false;
                ComboBoxListBoxEmployees3.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees4 == 1)
            {
                ComboBoxListBoxEmployees4.SelectedValue = Brigades[_numberBrigades].FourthFIO.ToString();
                TextBoxCustomName4.Text = "";
            }
            else
            {
                TextBoxCustomName4.Text = Brigades[_numberBrigades].FourthFIO.ToString();
                ComboBoxListBoxEmployees4.IsEnabled = false;
                ComboBoxListBoxEmployees4.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees5 == 1)
            {
                ComboBoxListBoxEmployees5.SelectedValue = Brigades[_numberBrigades].FifthFIO.ToString();
                TextBoxCustomName5.Text = "";
            }
            else
            {
                TextBoxCustomName5.Text = Brigades[_numberBrigades].FifthFIO.ToString();
                ComboBoxListBoxEmployees5.IsEnabled = false;
                ComboBoxListBoxEmployees5.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees6 == 1)
            {
                ComboBoxListBoxEmployees6.SelectedValue = Brigades[_numberBrigades].SixhFIO.ToString();
                TextBoxCustomName6.Text = "";
            }
            else
            {
                TextBoxCustomName6.Text = Brigades[_numberBrigades].SixhFIO.ToString();
                ComboBoxListBoxEmployees6.IsEnabled = false;
                ComboBoxListBoxEmployees6.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees7 == 1)
            {
                ComboBoxListBoxEmployees7.SelectedValue = Brigades[_numberBrigades].SeventhFIO.ToString();
                TextBoxCustomName7.Text = "";
            }
            else
            {
                TextBoxCustomName7.Text = Brigades[_numberBrigades].SeventhFIO.ToString();
                ComboBoxListBoxEmployees7.IsEnabled = false;
                ComboBoxListBoxEmployees7.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees8 == 1)
            {
                ComboBoxListBoxEmployees8.SelectedValue = Brigades[_numberBrigades].EigthFIO.ToString();
                TextBoxCustomName8.Text = "";
            }
            else
            {
                TextBoxCustomName8.Text = Brigades[_numberBrigades].EigthFIO.ToString();
                ComboBoxListBoxEmployees8.IsEnabled = false;
                ComboBoxListBoxEmployees8.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees9 == 1)
            {
                ComboBoxListBoxEmployees9.SelectedValue = Brigades[_numberBrigades].NinthFIO.ToString();
                TextBoxCustomName9.Text = "";
            }
            else
            {
                TextBoxCustomName9.Text = Brigades[_numberBrigades].NinthFIO.ToString();
                ComboBoxListBoxEmployees9.IsEnabled = false;
                ComboBoxListBoxEmployees9.SelectedItem = null;
            }

            if (Brigades[_numberBrigades].IsEmployees10 == 1)
            {
                ComboBoxListBoxEmployees10.SelectedValue = Brigades[_numberBrigades].TenthFIO.ToString();
                TextBoxCustomName10.Text = "";
            }
            else
            {
                TextBoxCustomName10.Text = Brigades[_numberBrigades].TenthFIO.ToString();
                ComboBoxListBoxEmployees10.IsEnabled = false;
                ComboBoxListBoxEmployees10.SelectedItem = null;
            }
        }
        #endregion

        #region CSE
        private void CreateButtonCommand(object sender, RoutedEventArgs e)
        {
            _isCreate = true;
            _isUpdate = false;
            PeopleGrid.IsEnabled = true;

            if (_isCreate == true)
            {
                NumberBrigades.Text = (Guid.NewGuid()).ToString();
                
                    TextBoxCustomName1.Text = "";
                    TextBoxListBoxEmployees1.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees1.Text = "";
                    TextBoxCustomName2.Text = "";
                    TextBoxListBoxEmployees2.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees2.Text = "";
                    TextBoxCustomName3.Text = "";
                    TextBoxListBoxEmployees3.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees3.Text = "";
                    TextBoxCustomName4.Text = "";
                    TextBoxListBoxEmployees4.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees4.Text = "";
                    TextBoxCustomName5.Text = "";
                    TextBoxListBoxEmployees5.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees5.Text = "";
                    TextBoxCustomName6.Text = "";
                    TextBoxListBoxEmployees6.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees6.Text = "";
                    TextBoxCustomName7.Text = "";
                    TextBoxListBoxEmployees7.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees7.Text = "";
                    TextBoxCustomName8.Text = "";
                    TextBoxListBoxEmployees8.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees8.Text = "";
                    TextBoxCustomName9.Text = "";
                    TextBoxListBoxEmployees9.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees9.Text = "";
                    TextBoxCustomName10.Text = "";
                    TextBoxListBoxEmployees10.Visibility = Visibility.Collapsed;
                    ComboBoxListBoxEmployees10.Text = "";
                IsEnabled = true;
            }
            else
            {
                MessageBox.Show("Вы уже создаёте новую запись");
            }
        }

        private void EditorButtonCommand(object sender, RoutedEventArgs e)
        {
            _isUpdate = !_isUpdate;
            PeopleGrid.IsEnabled = true;
            CheckBoxCustom1.IsEnabled = true;
            CheckBoxCustom2.IsEnabled = true;
            CheckBoxCustom3.IsEnabled = true;
            CheckBoxCustom4.IsEnabled = true;
            CheckBoxCustom5.IsEnabled = true;
            CheckBoxCustom6.IsEnabled = true;
            CheckBoxCustom7.IsEnabled = true;
            CheckBoxCustom8.IsEnabled = true;
            CheckBoxCustom9.IsEnabled = true;
            CheckBoxCustom10.IsEnabled = true;

            CheckBoxList1.IsEnabled = true;
            CheckBoxList2.IsEnabled = true;
            CheckBoxList3.IsEnabled = true;
            CheckBoxList4.IsEnabled = true;
            CheckBoxList5.IsEnabled = true;
            CheckBoxList6.IsEnabled = true;
            CheckBoxList7.IsEnabled = true;
            CheckBoxList8.IsEnabled = true;
            CheckBoxList9.IsEnabled = true;
            CheckBoxList10.IsEnabled = true;
        }

        private void SaveButtonCommand(object sender, RoutedEventArgs e)
        {
            PeopleGrid.IsEnabled = false;
            if (_isUpdate)
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var UpdateCommand = connection.CreateCommand();
                    UpdateCommand.CommandText = "UPDATE Brigades SET FirstFIO = $FirstFIO, IsEmployees1 = $IsEmployees1, SecondFIO = $SecondFIO, IsEmployees2 = $IsEmployees2, ThirdFIO = $ThirdFIO, IsEmployees3 = $IsEmployees3, FourthFIO = $FourthFIO, IsEmployees4 = $IsEmployees4, FifthFIO = $FifthFIO, IsEmployees5 = $IsEmployees5, SixhFIO = $SixhFIO, IsEmployees6 = $IsEmployees6, SeventhFIO = $SeventhFIO, IsEmployees7 = $IsEmployees7, EigthFIO = $EigthFIO, IsEmployees8 = $IsEmployees8, NinthFIO = $NinthFIO, IsEmployees9 = $IsEmployees9, TenthFIO = $TenthFIO, IsEmployees10 = $IsEmployees10 WHERE Id = $Id";

                    string Idstring = NumberBrigades.Text;
                    string FirstFIOstring;
                    string SecondFIOstring;
                    string ThirdFIOstring;
                    string FourthFIOstring;
                    string FifthFIOstring;
                    string SixhFIOstring;
                    string SeventhFIOstring;
                    string EigthFIOstring;
                    string NinthFIOstring;
                    string TenthFIOstring;

                    try
                    {
                        UpdateCommand.Parameters.AddWithValue("$Id", Idstring);

                        if (IsChecked1 == true)
                        {
                            IsEmployees1 = 1;
                            FirstFIOstring = ComboBoxListBoxEmployees1.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$FirstFIO", FirstFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees1", IsEmployees1);
                        }
                        else
                        {
                            IsEmployees1 = 0;
                            FirstFIOstring = TextBoxCustomName1.Text;
                            UpdateCommand.Parameters.AddWithValue("$FirstFIO", FirstFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees1", IsEmployees1);
                        }

                        if (IsChecked2 == true)
                        {
                            IsEmployees2 = 1;
                            SecondFIOstring = ComboBoxListBoxEmployees2.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$SecondFIO", SecondFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees2", IsEmployees2);
                        }
                        else
                        {
                            IsEmployees2 = 0;
                            SecondFIOstring = TextBoxCustomName2.Text;
                            UpdateCommand.Parameters.AddWithValue("$SecondFIO", SecondFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees2", IsEmployees2);
                        }

                        if (IsChecked3 == true)
                        {
                            IsEmployees3 = 1;
                            ThirdFIOstring = ComboBoxListBoxEmployees3.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$ThirdFIO", ThirdFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees3", IsEmployees3);
                        }
                        else
                        {
                            IsEmployees3 = 0;
                            ThirdFIOstring = TextBoxCustomName3.Text;
                            UpdateCommand.Parameters.AddWithValue("$ThirdFIO", ThirdFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees3", IsEmployees3);
                        }

                        if (IsChecked4 == true)
                        {
                            IsEmployees4 = 1;
                            FourthFIOstring = ComboBoxListBoxEmployees4.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$FourthFIO", FourthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees4", IsEmployees4);
                        }
                        else
                        {
                            IsEmployees4 = 0;
                            FourthFIOstring = TextBoxCustomName4.Text;
                            UpdateCommand.Parameters.AddWithValue("$FourthFIO", FourthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees4", IsEmployees4);
                        }

                        if (IsChecked5 == true)
                        {
                            IsEmployees5 = 1;
                            FifthFIOstring = ComboBoxListBoxEmployees5.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$FifthFIO", FifthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees5", IsEmployees5);
                        }
                        else
                        {
                            IsEmployees5 = 0;
                            FifthFIOstring = TextBoxCustomName5.Text;
                            UpdateCommand.Parameters.AddWithValue("$FifthFIO", FifthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees5", IsEmployees5);
                        }

                        if (IsChecked6 == true)
                        {
                            IsEmployees6 = 1;
                            SixhFIOstring = ComboBoxListBoxEmployees6.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$SixhFIO", SixhFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees6", IsEmployees6);
                        }
                        else
                        {
                            IsEmployees6 = 0;
                            SixhFIOstring = TextBoxCustomName6.Text;
                            UpdateCommand.Parameters.AddWithValue("$SixhFIO", SixhFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees6", IsEmployees6);

                        }

                        if (IsChecked7 == true)
                        {
                            IsEmployees7 = 1;
                            SeventhFIOstring = ComboBoxListBoxEmployees7.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$SeventhFIO", SeventhFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees7", IsEmployees7);
                        }
                        else
                        {
                            IsEmployees7 = 0;
                            SeventhFIOstring = TextBoxCustomName7.Text;
                            UpdateCommand.Parameters.AddWithValue("$SeventhFIO", SeventhFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees7", IsEmployees7);
                        }

                        if (IsChecked8 == true)
                        {
                            IsEmployees8 = 1;
                            EigthFIOstring = ComboBoxListBoxEmployees8.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$EigthFIO", EigthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees8", IsEmployees8);
                        }
                        else
                        {
                            IsEmployees8 = 0;
                            EigthFIOstring = TextBoxCustomName8.Text;
                            UpdateCommand.Parameters.AddWithValue("$EigthFIO", EigthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees8", IsEmployees8);
                        }

                        if (IsChecked9 == true)
                        {
                            IsEmployees9 = 1;
                            NinthFIOstring = ComboBoxListBoxEmployees9.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$NinthFIO", NinthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees9", IsEmployees9);
                        }
                        else
                        {
                            NinthFIOstring = TextBoxCustomName9.Text;
                            UpdateCommand.Parameters.AddWithValue("$NinthFIO", NinthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees9", IsEmployees9);
                        }

                        if (IsChecked10 == true)
                        {
                            IsEmployees10 = 1;
                            TenthFIOstring = ComboBoxListBoxEmployees10.SelectedValue.ToString();
                            UpdateCommand.Parameters.AddWithValue("$TenthFIO", TenthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees10", IsEmployees10);
                        }
                        else
                        {
                            IsEmployees10 = 0;
                            TenthFIOstring = TextBoxCustomName10.Text;
                            UpdateCommand.Parameters.AddWithValue("$TenthFIO", TenthFIOstring);
                            UpdateCommand.Parameters.AddWithValue("$IsEmployees10", IsEmployees10);
                        }

                        UpdateCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно обновлена");
                        unChekedAll();
                        _isUpdate = false;
                        PeopleGrid.IsEnabled = false;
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

                    InsertCommand.CommandText = "INSERT INTO Brigades(Id, FirstFIO, IsEmployees1, SecondFIO, IsEmployees2, ThirdFIO, IsEmployees3, FourthFIO, IsEmployees4, FifthFIO, IsEmployees5, SixhFIO, IsEmployees6, SeventhFIO, IsEmployees7, EigthFIO, IsEmployees8, NinthFIO, IsEmployees9, TenthFIO, IsEmployees10) VALUES ($Id, $FirstFIO,  $IsEmployees1, $SecondFIO, $IsEmployees2, $ThirdFIO, $IsEmployees3, $FourthFIO, $IsEmployees4, $FifthFIO, $IsEmployees5, $SixhFIO, $IsEmployees6, $SeventhFIO, $IsEmployees7, $EigthFIO, $IsEmployees8, $NinthFIO, $IsEmployees9, $TenthFIO, $IsEmployees10)";

                    string IDstring = Guid.NewGuid().ToString();
                    NumberBrigades.Text = IDstring;

                    string FirstFIOstring;
                    IsEmployees1 = IsChecked1 == true ? 1 : 0;
                    if (IsEmployees1 == 1)
                    {
                        FirstFIOstring = ComboBoxListBoxEmployees1.SelectedValue.ToString();
                       
                    }
                    else if (IsEmployees1 == 0)
                    {
                        FirstFIOstring = TextBoxCustomName1.Text;
                    }
                    else
                    {
                        FirstFIOstring = "";
                    }

                    string SecondFIOstring = TextBoxCustomName2.Text;
                    IsEmployees2 = IsChecked2 == true ? 1 : 0;
                    if (IsEmployees2 == 1)
                    {
                        SecondFIOstring = ComboBoxListBoxEmployees2.SelectedValue.ToString();
                    }
                    else if (IsEmployees2 == 0)
                    {
                        SecondFIOstring = TextBoxCustomName2.Text;
                    }
                    else
                    {
                        SecondFIOstring = "";
                    }

                    string ThirdFIOstring = TextBoxCustomName3.Text;
                    IsEmployees3 = IsChecked3 == true ? 1 : 0;
                    if (IsEmployees3 == 1)
                    {
                        ThirdFIOstring = ComboBoxListBoxEmployees3.SelectedValue.ToString();
                    }
                    else if (IsEmployees3 == 0)
                    {
                        ThirdFIOstring = TextBoxCustomName3.Text;
                    }
                    else
                    {
                        ThirdFIOstring = "";
                    }

                    string FourthFIOstring = TextBoxCustomName4.Text;
                    IsEmployees4 = IsChecked4 == true ? 1 : 0;
                    if (IsEmployees4 == 1)
                    {
                        FourthFIOstring = ComboBoxListBoxEmployees4.SelectedValue.ToString();
                    }
                    else if (IsEmployees4 == 0)
                    {
                        FourthFIOstring = TextBoxCustomName4.Text;
                    }
                    else 
                    {
                        FourthFIOstring = "";
                    }

                    string FifthFIOstring = TextBoxCustomName5.Text;
                    IsEmployees5 = IsChecked5 == true ? 1 : 0;
                    if (IsEmployees5 == 1)
                    {
                        FifthFIOstring = ComboBoxListBoxEmployees5.SelectedValue.ToString();
                    }
                    else if (IsEmployees5 == 0)
                    {
                        FifthFIOstring = TextBoxCustomName5.Text;
                    }
                    else
                    {
                        FifthFIOstring = "";
                    }

                    string SixhFIOstring = TextBoxCustomName6.Text;
                    IsEmployees6 = IsChecked6 == true ? 1 : 0;
                    if (IsEmployees6 == 1)
                    {
                        SixhFIOstring = ComboBoxListBoxEmployees6.SelectedValue.ToString();
                    }
                    else if (IsEmployees6 == 0)
                    {
                        SixhFIOstring = TextBoxCustomName6.Text;
                    }
                    else
                    {
                        SixhFIOstring = "";
                    }

                    string SeventhFIOstring = TextBoxCustomName7.Text;
                    IsEmployees7 = IsChecked7 == true ? 1 : 0;
                    if (IsEmployees7 == 1)
                    {
                        SeventhFIOstring = ComboBoxListBoxEmployees7.SelectedValue.ToString();
                    }
                    else if (IsEmployees7 == 0)
                    {
                        SeventhFIOstring = TextBoxCustomName7.Text;
                    }
                    else
                    {
                        SeventhFIOstring = "";
                    }


                    string EigthFIOstring = TextBoxCustomName8.Text;
                    IsEmployees8 = IsChecked8 == true ? 1 : 0;
                    if (IsEmployees8 == 1)
                    {
                        EigthFIOstring = ComboBoxListBoxEmployees8.SelectedValue.ToString();
                    }
                    else if (IsEmployees8 == 0)
                    {
                        EigthFIOstring = TextBoxCustomName8.Text;
                    }
                    else
                    {
                        EigthFIOstring = "";
                    }

                    string NinthFIOstring = TextBoxCustomName9.Text;
                    IsEmployees9 = IsChecked9 == true ? 1 : 0;
                    if (IsEmployees9 == 1)
                    {
                        NinthFIOstring = ComboBoxListBoxEmployees9.SelectedValue.ToString();
                    }
                    else if (IsEmployees9 == 0)
                    {
                        NinthFIOstring = TextBoxCustomName9.Text;
                    }
                    else
                    {
                        NinthFIOstring = "";
                    }

                    string TenthFIOstring = TextBoxCustomName10.Text;
                    IsEmployees10 = IsChecked10 == true ? 1 : 0;
                    if (IsEmployees10 == 1)
                    {
                        TenthFIOstring = ComboBoxListBoxEmployees10.SelectedValue.ToString();
                    }
                    else if (IsEmployees10 == 0)
                    {
                        TenthFIOstring = TextBoxCustomName10.Text;
                    }
                    else
                    {
                        TenthFIOstring = "";
                    }

                        try
                        {
                            InsertCommand.Parameters.AddWithValue("Id", IDstring);

                            InsertCommand.Parameters.AddWithValue("$FirstFIO", FirstFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees1", IsEmployees1);

                            InsertCommand.Parameters.AddWithValue("$SecondFIO", SecondFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees2", IsEmployees2);

                            InsertCommand.Parameters.AddWithValue("$ThirdFIO", ThirdFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees3", IsEmployees3);

                            InsertCommand.Parameters.AddWithValue("$FourthFIO", FourthFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees4", IsEmployees4);

                            InsertCommand.Parameters.AddWithValue("$FifthFIO", FifthFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees5", IsEmployees5);

                            InsertCommand.Parameters.AddWithValue("$SixhFIO", SixhFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees6", IsEmployees6);

                            InsertCommand.Parameters.AddWithValue("$SeventhFIO", SeventhFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees7", IsEmployees7);

                            InsertCommand.Parameters.AddWithValue("$EigthFIO", EigthFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees8", IsEmployees8);

                            InsertCommand.Parameters.AddWithValue("$NinthFIO", NinthFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees9", IsEmployees9);

                            InsertCommand.Parameters.AddWithValue("$TenthFIO", TenthFIOstring);
                            InsertCommand.Parameters.AddWithValue("$IsEmployees10", IsEmployees10);

                            InsertCommand.ExecuteNonQuery();
                            MessageBox.Show("Запись успешно добавлена");
                            unChekedAll();
                            PeopleGrid.IsEnabled = false;
                            
                            //data_show();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message);
                        }
                }
            }
        }
        #endregion

        #region CheckButton
        #region CheckBox 1 men
        private void CheckBoxList1_Checked(object sender, RoutedEventArgs e)
        {            
            ComboBoxListBoxEmployees1.IsEnabled = true;
            TextBoxCustomName1.Text = "";
            TextBoxCustomName1.IsEnabled = false;
            CheckBoxCustom1.IsChecked = false;
            IsChecked1 = true;
        }

        private void UnchekedList1(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees1.IsEnabled = false;
            IsChecked1 = false;
        }

        private void CheckBoxCustom1_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees1.Text = "";
            ComboBoxListBoxEmployees1.IsEnabled = false;
            TextBoxCustomName1.IsEnabled = true;
            CheckBoxList1.IsChecked = false;
            IsChecked1 = false;
        }

        private void UncheckedCustom1(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName1.IsEnabled = false;             
        }
        #endregion

        #region CheckBox 2 men
        private void CheckBoxList2_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees2.IsEnabled = true;
            TextBoxCustomName2.Text = "";
            TextBoxCustomName2.IsEnabled = false;
            CheckBoxCustom2.IsChecked = false;
            IsChecked2 = true;
        }

        private void UncheckedList2(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees2.IsEnabled = false;
            IsChecked2 = false;
        }

        private void CheckBoxCustom2_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees2.Text = "";
            ComboBoxListBoxEmployees2.IsEnabled = false;
            TextBoxCustomName2.IsEnabled = true;
            CheckBoxList2.IsChecked = false;
            IsChecked2 = false;
        }

        private void UncheckedCustom2(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName2.IsEnabled = false;
        }
        #endregion

        #region CheckBox 3 men
        private void CheckBoxList3_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName3.Text = "";
            ComboBoxListBoxEmployees3.IsEnabled = true;
            TextBoxCustomName3.IsEnabled = false;
            CheckBoxCustom3.IsChecked = false;
            IsChecked3 = true;
        }

        private void CheckBoxList3_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees3.IsEnabled = false;
            IsChecked3 = false;
        }

        private void CheckBoxCustom3_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees3.Text = "";
            ComboBoxListBoxEmployees3.IsEnabled = false;
            TextBoxCustomName3.IsEnabled = true;
            CheckBoxList3.IsChecked = false;
            IsChecked3 = false;
        }

        private void CheckBoxCustom3_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName3.IsEnabled = false;
        }
        #endregion

        #region CheckBox 4 men
        private void CheckBoxList4_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName4.Text = "";
            ComboBoxListBoxEmployees4.IsEnabled = true;
            TextBoxCustomName4.IsEnabled = false;
            CheckBoxCustom4.IsChecked = false;
            IsChecked4 = true;
        }
        private void CheckBoxList4_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees4.IsEnabled = false;
            IsChecked4 = false;
        }

        private void CheckBoxCustom4_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees4.Text = "";
            ComboBoxListBoxEmployees4.IsEnabled = false;
            TextBoxCustomName4.IsEnabled = true;
            CheckBoxList4.IsChecked = false;
            IsChecked4 = false;
        }

        private void CheckBoxCustom4_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName4.IsEnabled = false;
        }
        #endregion

        #region CheckBox 5 men
        private void CheckBoxList5_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName5.Text = "";
            ComboBoxListBoxEmployees5.IsEnabled = true;
            TextBoxCustomName5.IsEnabled = false;
            CheckBoxCustom5.IsChecked = false;
            IsChecked5 = true;
        }

        private void CheckBoxList5_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees5.IsEnabled = false;
            IsChecked5 = false;
        }

        private void CheckBoxCustom5_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees5.Text = "";
            ComboBoxListBoxEmployees5.IsEnabled = false;
            TextBoxCustomName5.IsEnabled = true;
            CheckBoxList5.IsChecked = false;
            IsChecked5 = false;
        }


        private void CheckBoxCustom5_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName5.IsEnabled = false;
        }

        #endregion

        #region CheckBox 6 men
        private void CheckBoxList6_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName6.Text = "";
            ComboBoxListBoxEmployees6.IsEnabled = true;
            TextBoxCustomName6.IsEnabled = false;
            CheckBoxCustom6.IsChecked = false;
            IsChecked6 = true;
        }

        private void CheckBoxCustom6_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees6.Text = "";
            ComboBoxListBoxEmployees6.IsEnabled = false;
            TextBoxCustomName6.IsEnabled = true;
            CheckBoxList6.IsChecked = false;
            IsChecked6 = false;
        }

        private void CheckBoxList6_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees6.IsEnabled = false;
            IsChecked6 = false;
        }

        private void CheckBoxCustom6_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName6.IsEnabled = false;
        }
        #endregion

        #region CheckBox 7 men
        private void CheckBoxList7_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName7.Text = "";
            ComboBoxListBoxEmployees7.IsEnabled = true;
            TextBoxCustomName7.IsEnabled = false;
            CheckBoxCustom7.IsChecked = false;
            IsChecked7 = true;
        }

        private void CheckBoxList7_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees7.IsEnabled = false;
            IsChecked7 = false;
        }

        private void CheckBoxCustom7_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees7.Text = "";
            ComboBoxListBoxEmployees7.IsEnabled = false;
            TextBoxCustomName7.IsEnabled = true;
            CheckBoxList7.IsChecked = false;
            IsChecked7 = false;
        }

        private void CheckBoxCustom7_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName7.IsEnabled = false;
        }
        #endregion

        #region CheckBox 8 men
        private void CheckBoxList8_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName8.Text = "";
            ComboBoxListBoxEmployees8.IsEnabled = true;
            TextBoxCustomName8.IsEnabled = false;
            CheckBoxCustom8.IsChecked = false;
            IsChecked8 = true;
        }

        private void CheckBoxList8_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees8.IsEnabled = false;
            IsChecked8 = false;
        }

        private void CheckBoxCustom8_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees8.Text = "";
            ComboBoxListBoxEmployees8.IsEnabled = false;
            TextBoxCustomName8.IsEnabled = true;
            CheckBoxList8.IsChecked = false;
            IsChecked8 = false;
        }
        private void CheckBoxCustom8_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName8.IsEnabled = false;
        }
        #endregion

        #region CheckBox 9 men
        private void CheckBoxList9_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName9.Text = "";
            ComboBoxListBoxEmployees9.IsEnabled = true;
            TextBoxCustomName9.IsEnabled = false;
            CheckBoxCustom9.IsChecked = false;
            IsChecked9 = true;
        }

        private void CheckBoxList9_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees9.IsEnabled = false;
            IsChecked9 = false;
        }

        private void CheckBoxCustom9_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees9.Text = "";
            ComboBoxListBoxEmployees9.IsEnabled = false;
            TextBoxCustomName9.IsEnabled = true;
            CheckBoxList9.IsChecked = false;
            IsChecked9 = false;
        }

        private void CheckBoxCustom9_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName9.IsEnabled = false;
        }
        #endregion

        #region CheckBox 10 men
        private void CheckBoxList10_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName10.Text = "";
            ComboBoxListBoxEmployees10.IsEnabled = true;
            TextBoxCustomName10.IsEnabled = false;
            CheckBoxCustom10.IsChecked = false;
            IsChecked10 = true;
        }

        private void CheckBoxList10_Unchecked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees10.IsEnabled = false;
            IsChecked10 = false;
        }

        private void CheckBoxCustom10_Checked(object sender, RoutedEventArgs e)
        {
            ComboBoxListBoxEmployees10.Text = "";
            ComboBoxListBoxEmployees10.IsEnabled = false;
            TextBoxCustomName10.IsEnabled = true;
            CheckBoxList10.IsChecked = false;
            IsChecked10 = false;
        }

        private void CheckBoxCustom10_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxCustomName10.IsEnabled = false;
        }



        #endregion

        #endregion

       
    }
}
