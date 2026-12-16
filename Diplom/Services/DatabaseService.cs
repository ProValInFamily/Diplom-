using Diplom.Infrastructure;
using Diplom.Interface;
using Diplom.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Markup;

namespace Diplom.Model.Services
{
    public class DatabaseService(ApplicationContext context) : IDatabaseService
    {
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

        public UserModel GetUser(string login)
        {
            var user = context.Users.ToList();
            return context.Users.FirstOrDefault(p => p.Login == login);
        }

        //test
        public List<ProfileModel> GetAllProfile() => context.Profile.ToList();       

        public ProfileModel GetProfile(string nameUser)
        {
            var profile = context.Users.ToList();
            return context.Profile.FirstOrDefault(p => p.Name == nameUser);
        }

        public bool AddProfile(ProfileModel profileModel)
        {
            try
            {
                if (context.Profile.Any(u => u.Name == profileModel.Name))
                {
                    return false;
                }
               
                context.Profile.Add(profileModel);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
       
        #endregion

        #region Файлы
        public bool AddFile(FileModel fileModel)
        {
            try
            {
                if (context.Files.Any(u => u.FileName == fileModel.FileName))
                {
                    return false;
                }

                context.Files.Add(fileModel);
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }

        public List<FileModel> GetAllFile() => context.Files.ToList();

        public FileModel GetFile(string fileName) => context.Files.FirstOrDefault(p => p.FileName == fileName);

      

        #endregion

        //Заявки
        //public bool AddApplication(Application applicationModel)
        //{
        //    try
        //    {
        //        if (context.Applications.Any(u => u.FileName == applicationModel.FileName))
        //        {
        //            return false;
        //        }

        //        context.Files.Add(fileModel);
        //        context.SaveChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        Debug.WriteLine(ex.Message);
        //        return false;
        //    }
        //}

        //public List<Application> GetAllApplications() => context.Applications.ToList();

        //public Application GetApplication(string fileName) => context.Applications.FirstOrDefault(p => p.FileName == fileName);
    }
}
