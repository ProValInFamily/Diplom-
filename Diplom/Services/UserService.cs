using Diplom.Infrastructure;
using Diplom.Interface;
using Diplom.Model;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom.Services
{
    public class UserService(ApplicationContext context)
    {
        //2 вариант
        #region Пользователи
        public bool AddUser(UserModel userModel)
        {
            try
            {
                if (context.Users.Any(u => u.Login == userModel.Login))
                {
                    return false;
                }
                userModel.Password = BCrypt.Net.BCrypt.HashPassword(userModel.Password);
                context.Users.Add(userModel);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public List<UserModel> GetAllUser() => context.Users.ToList();

        public UserModel GetUser(string login) => context.Users.FirstOrDefault(p => p.Login == login);
        #endregion


        // 1 вариант
        //public UserModel GetUsers(string login)
        //{


        //    using (var connection = new SqliteConnection("Data Source=DiplomDB.db"))
        //    {
        //        connection.Open();
        //        using (var command = new SqliteCommand("SELECT * FROM Users WHERE Login = @Login"))
        //        {
        //            command.Parameters.AddWithValue("@Login", login);
        //            using (var reader = command.ExecuteReader())
        //            {
        //                if (reader.Read())
        //                {
        //                    return new UserModel
        //                    {
        //                        Id = Guid.Parse(reader.GetString(reader.GetOrdinal("Id"))),
        //                        Login = reader.GetString(reader.GetOrdinal("Username")),
        //                        Password = reader.GetString(reader.GetOrdinal("Password"))
        //                    };
        //                }
        //            }
        //        }

        //    }
        //    return null;
        //}
    }
}
