using Diplom.Model;
using Diplom.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Primitives;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для ListOfEmployeesControl.xaml
    /// </summary>
    public partial class ListOfEmployeesControl : UserControl
    {
        public ListOfEmployeesControl()
        {
            InitializeComponent();
            data_show();
        }

        #region Variables
        private bool _isCreate = false;
        private bool _isUpdate = false;
        private List<EmployeesModel> _employeesList = new List<EmployeesModel>();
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
                    SelectCommand.CommandText = "SELECT * FROM Employees";

                    using (var reader = SelectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new EmployeesModel
                            {
                                Id = reader.GetGuid(0),
                                FIO = reader.GetString(1),
                                Division = reader.GetString(2),
                                DateOfEmployment = reader.GetString(3), //возможно будет ошибка
                                WorkExperience = reader.GetString(4), //возможно будет ошибка
                                Phone = reader.GetString(5),
                                Salary = reader.GetString(6)
                                
                            };
                            

                            string[] string_date = data.DateOfEmployment.Split(new char[] { '.' });
                            int day = Convert.ToInt32(string_date[0]);
                            int month = Convert.ToInt32(string_date[1]);
                            int year = Convert.ToInt32(string_date[2]);

                            DateTime _dateOfEmployment = new DateTime(year, month, day);
                            //здесь падает

                            DateTime datenow = DateTime.Now;
                            int Experience = datenow.Year - _dateOfEmployment.Year;
                            

                            IdText.Text = data.Id.ToString();
                            FIOText.Text = data.FIO.ToString();
                            DivisionText.Text = data.Division.ToString();
                            WorkExperienceText.Text = data.WorkExperience.ToString(); //возможно будет ошибка
                            DateOfEmploymentText.Text = data.DateOfEmployment.ToString(); //возможно будет ошибка
                            PhoneText.Text = data.Phone.ToString();
                            SalaryText.Text = data.Salary.ToString();

                            _employeesList.Add
                                (new EmployeesModel
                                {
                                    Id = reader.GetGuid(0),
                                    FIO = reader.GetString(1),
                                    Division = reader.GetString(2), 
                                    DateOfEmployment = reader.GetString(3),//возможно будет ошибка
                                    WorkExperience = Experience.ToString(), //возможно будет ошибка
                                    Phone = reader.GetString(5),
                                    Salary = reader.GetString(6)
                                }
                                );
                        }
                    }
                    if (_employeesList.Count > 0)
                    {
                        _currentIndex = 0;
                    }
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        } //проверить

        #region Кнопки листания
        private void PrevContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex--;
            if (_currentIndex <= 0)
            {
                _currentIndex = _employeesList.Count;
            }
            if (_currentIndex <= _employeesList.Count)
            {
                var currentItem = _employeesList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                FIOText.Text = currentItem.FIO.ToString();
                DivisionText.Text = currentItem.Division.ToString();
                WorkExperienceText.Text = currentItem.WorkExperience.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                SalaryText.Text = currentItem.Salary.ToString();
                DateOfEmploymentText.Text = currentItem.DateOfEmployment.ToString();
            }
        } //+

        private void NextContentCommand(object sender, RoutedEventArgs e)
        {
            _currentIndex++;
            if (_currentIndex <= _employeesList.Count)
            {
                var currentItem = _employeesList[_currentIndex - 1];
                IdText.Text = currentItem.Id.ToString();
                FIOText.Text = currentItem.FIO.ToString();
                DivisionText.Text = currentItem.Division.ToString();
                WorkExperienceText.Text = currentItem.WorkExperience.ToString();
                PhoneText.Text = currentItem.Phone.ToString();
                SalaryText.Text = currentItem.Salary.ToString();
                DateOfEmploymentText.Text = currentItem.DateOfEmployment.ToString();
            }
            else
            {
                _currentIndex = 0;
            }
        } //+
        #endregion

        #region CSE button
        private void CreateButtonCommand(object sender, RoutedEventArgs e)
        {
            _isCreate = true;
            _isUpdate = false;
            FIOText.IsEnabled = true;
            DivisionText.IsEnabled = true;
            PhoneText.IsEnabled = true;
            SalaryText.IsEnabled = true;
            DateOfEmploymentText.IsEnabled = true;
            calendarDisplay.IsEnabled = true;

            if (_isCreate == true)
            {
                IdText.Text = (Guid.NewGuid()).ToString();
                FIOText.Text = "";
                DivisionText.Text = "";
                PhoneText.Text = "";
                SalaryText.Text = "";
                DateOfEmploymentText.Text = "";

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
            DivisionText.IsEnabled = true;
            PhoneText.IsEnabled = true;
            SalaryText.IsEnabled = true;
            DateOfEmploymentText.IsEnabled = true;
            calendarDisplay.IsEnabled = true;
        } //+

        private void SaveButtonCommand(object sender, RoutedEventArgs e)
        {
            if (_isUpdate)
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var UpdateCommand = connection.CreateCommand();
                    UpdateCommand.CommandText = "UPDATE Employees SET FIO = $FIO, Division = $Division, DateOfEmployment = $DateOfEmployment, WorkExperience = $WorkExperience ,Phone = $Phone, Salary = $Salary WHERE Id = $Id";


                    
                    string IDstring = IdText.Text;
                    string FIOstring = FIOText.Text;
                    string DIVISIONstring = DivisionText.Text;
                    string DATEOFEMPLOYMENTstring = DateOfEmploymentText.Text;
                    string WORKEXPERIENCEstring = WorkExperienceText.Text;
                    string PHONEstring = PhoneText.Text;
                    string SALARYstring = SalaryText.Text;
                    DateTime _dateOfEmployment = DateTime.Parse(DateOfEmploymentText.Text);
                    DateTime datenow = DateTime.Now;
                    int Experience = datenow.Year - _dateOfEmployment.Year;
                    WorkExperienceText.Text = Experience.ToString();

                    try
                    {
                        UpdateCommand.Parameters.AddWithValue("$Id", IDstring);
                        UpdateCommand.Parameters.AddWithValue("$FIO", FIOstring);
                        UpdateCommand.Parameters.AddWithValue("$Division", DIVISIONstring);
                        UpdateCommand.Parameters.AddWithValue("$DateOfEmployment", DATEOFEMPLOYMENTstring);
                        UpdateCommand.Parameters.AddWithValue("$WorkExperience", WORKEXPERIENCEstring);
                        UpdateCommand.Parameters.AddWithValue("$Phone", PHONEstring);
                        UpdateCommand.Parameters.AddWithValue("$Salary", SALARYstring);
                        UpdateCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно обновлена");
                        FIOText.IsEnabled = false;
                        DivisionText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        SalaryText.IsEnabled = false;
                        DateOfEmploymentText.IsEnabled = false;
                        calendarDisplay.IsEnabled = false;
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

                    InsertCommand.CommandText = "INSERT INTO Employees(Id, FIO, Division, DateOfEmployment, WorkExperience, Phone, Salary) VALUES ($Id, $FIO, $Division, $DateOfEmployment, $WorkExperience, $Phone, $Salary)"; //исправить надо

                    string IDstring = Guid.NewGuid().ToString();
                    string FIOstring = FIOText.Text;
                    string DIVISIONstring = DivisionText.Text;
                    string DATEOFEMPLOYMENTstring = DateOfEmploymentText.Text;
                    string PHONEstring = PhoneText.Text;
                    string SALARYstring = SalaryText.Text;
                    DateTime _dateOfEmployment = DateTime.Parse(DateOfEmploymentText.Text);
                    DateTime datenow = DateTime.Now;
                    int Experience = datenow.Year - _dateOfEmployment.Year;
                    string EXPERIENCEstring = Experience.ToString();
                    WorkExperienceText.Text = Experience.ToString();

                    try
                    {
                        InsertCommand.Parameters.AddWithValue("$Id", IDstring);
                        InsertCommand.Parameters.AddWithValue("$FIO", FIOstring);
                        InsertCommand.Parameters.AddWithValue("$Division", DIVISIONstring);
                        InsertCommand.Parameters.AddWithValue("$DateOfEmployment", DATEOFEMPLOYMENTstring);
                        InsertCommand.Parameters.AddWithValue("$Phone", PHONEstring);
                        InsertCommand.Parameters.AddWithValue("$Salary", SALARYstring);
                        InsertCommand.Parameters.AddWithValue("$WorkExperience", EXPERIENCEstring);
                        InsertCommand.ExecuteNonQuery();
                        MessageBox.Show("Запись успешно добавлена");
                        FIOText.IsEnabled = false;
                        DivisionText.IsEnabled = false;
                        PhoneText.IsEnabled = false;
                        SalaryText.IsEnabled = false;
                        DateOfEmploymentText.IsEnabled = false;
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
                DateOfEmploymentText.Text = dateTime.ToString("dd.MM.yyyy");
                CalendarPopup.IsOpen = false;
            }
        }
    }
}
