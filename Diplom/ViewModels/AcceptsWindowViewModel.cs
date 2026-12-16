using Diplom.Base;
using Diplom.Models;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using System.Linq;

namespace Diplom.ViewModels
{
    public class AcceptsWindowViewModel : WindowBaseViewModel
    {
        private string _taskTextAdd;
        private Guid _id;
        private DateTime _selectedDate;
        private AcceptsModel _selectedTask;
        private ObservableCollection<AcceptsModel> _taskItems;
        private bool isEdit = false;
        private DateTime DateNow;
        #region GetSet
        public AcceptsModel SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged(nameof(SelectedTask));
            }
        }
        public Guid Id
        {
            get => _id;
            set
            {
                _id = value;
                OnPropertyChanged(nameof(Id));
            }
        }
        public ObservableCollection<AcceptsModel> TaskItems
        {
            get => _taskItems;
            set
            {
                _taskItems = value;
                OnPropertyChanged(nameof(TaskItems));
            }
        }
        public string taskTextAdd
        {
            get => _taskTextAdd;
            set
            {
                _taskTextAdd = value;
                OnPropertyChanged(nameof(taskTextAdd));
            }
        }
        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
            }
        }
        #endregion

        public AcceptsWindowViewModel()
        {
            DeleteTaskClick = new RelayCommand(DeleteTask);
            EditorTaskClick = new RelayCommand(EditorTask);
            AddTaskClick = new RelayCommand(AddTask);
            TaskItems = new ObservableCollection<AcceptsModel>();
            DateNow = DateTime.Today;
            SelectedDate = DateNow;
            data_show();
        }

        private void data_show()
        {
            try
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var SelectCommand = connection.CreateCommand();
                    SelectCommand.CommandText = "SELECT * FROM Accepts";
                    using (var reader = SelectCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var data = new AcceptsModel
                            {
                                Id = reader.GetGuid(0),
                                Accepts = reader.GetString(1),
                                Date = reader.GetDateTime(2)
                            };
                            TaskItems.Add(new AcceptsModel { Id = data.Id, Accepts = data.Accepts, Date = data.Date });
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteTask(object obj)
        {
            using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
            {
                connection.Open();
                var DeleteCommand = connection.CreateCommand();
                DeleteCommand.CommandText = "DELETE FROM Accepts WHERE Id = $Id";

                try
                {
                    DeleteCommand.Parameters.AddWithValue("$Id", SelectedTask.Id);
                    DeleteCommand.ExecuteNonQuery();
                    TaskItems.Remove(SelectedTask);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void AddTask(object obj)
        {
            using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
            {
                connection.Open();
                var InsertCommand = connection.CreateCommand();
                InsertCommand.CommandText = "INSERT INTO Accepts(Id, Accepts, Date) VALUES ($Id, $Accepts, $Date)";

                Guid id = Guid.NewGuid();
                string accept = taskTextAdd;
                DateTime date = SelectedDate.Date;
                try
                {
                    InsertCommand.Parameters.AddWithValue("$Id", id);
                    InsertCommand.Parameters.AddWithValue("$Accepts", accept);
                    InsertCommand.Parameters.AddWithValue("$Date", date.ToString("yyyy-MM-dd"));
                    InsertCommand.ExecuteNonQuery();
                    TaskItems.Add(new AcceptsModel { Id = id, Accepts = accept, Date = date });
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void EditorTask(object obj)
        {
            if (!isEdit)
            {
                if(SelectedTask != null)
                {
                    isEdit = true;

                    Id = SelectedTask.Id;
                    taskTextAdd = SelectedTask.Accepts;
                    SelectedDate = SelectedTask.Date;
                }
                else MessageBox.Show("Пожалуйста, выберите элемент из списка!");
            }
            else
            {
                using (var connection = new SqliteConnection("Data Source = DiplomDB.db"))
                {
                    connection.Open();
                    var UpdateCommand = connection.CreateCommand();
                    UpdateCommand.CommandText = "UPDATE Accepts SET Accepts = $Accepts, Date = $Date WHERE Id = $Id";

                    Guid id = Id;
                    string accept = taskTextAdd;
                    DateTime date = SelectedDate;

                    try
                    {
                        UpdateCommand.Parameters.AddWithValue("$Id", id);
                        UpdateCommand.Parameters.AddWithValue("$Accepts", accept);
                        UpdateCommand.Parameters.AddWithValue("$Date", date.ToString("yyyy-MM-dd"));
                        UpdateCommand.ExecuteNonQuery();
                        TaskItems.Clear();
                        data_show();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }

                isEdit = false;
            }
        }


        #region ICommand
        public ICommand DeleteTaskClick { get; }
        public ICommand EditorTaskClick { get; }
        public ICommand AddTaskClick { get; }
        #endregion

    }
}
