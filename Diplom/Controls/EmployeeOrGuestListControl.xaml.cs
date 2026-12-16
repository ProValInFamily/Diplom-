using Diplom.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Controls;

namespace Diplom.Controls
{
    /// <summary>
    /// Логика взаимодействия для EmployeeOrGuestListControl.xaml
    /// </summary>
    public partial class EmployeeOrGuestListControl : UserControl
    {
        public event EventHandler ValueChanged;

        public List<string> Employees { get; set; }
        public EmployeeOrGuestListControl()
        {
            InitializeComponent();
            Employees = new List<string>();
            ComboBoxListBoxEmployees.ItemsSource = Employees;
            LoadEmployeesFromDB();
        }

        private void LoadEmployeesFromDB()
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

                            Employees.Add(data.FIO);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void RadioButtonList_Checked(object sender, RoutedEventArgs e)
        {
            if (RadioButtonList.IsChecked == true)
            ComboBoxListBoxEmployees.IsEnabled = true;
            TextBoxCustomName.IsEnabled = false;
        }

       private void RadioButtonCustom_Checked(object sender, RoutedEventArgs e)
       {
            if (RadioButtonCustom.IsChecked == true)                
            TextBoxCustomName.IsEnabled = true;
            ComboBoxListBoxEmployees.IsEnabled = false;
       }

        //public string GetSelectedEmployee()
        //{
        //    if (RadioButtonList.IsChecked == true)
        //    {
        //        return ListBoxEmployeeName.SelectedItem as string;
        //    }
        //    else if (RadioButtonCustom.IsChecked == true)
        //    {
        //        return TextBoxCustomName.Text;
        //    }
        //    return null;
        //}

        //public void SetEmployees(List<string> employees)
        //{
        //    Employees = employees;
        //    ListBoxEmployeeName.ItemsSource = Employees;
        //}

      

        private void ComboBoxListBoxEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }
    }
}
