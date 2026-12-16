using Diplom.Model;
using Diplom.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Diplom.Interface
{
    public interface IDatabaseService
    {
        List<UserModel> GetAllUser();
        UserModel GetUser(string username);
        bool AddUser(UserModel userModel);

        List<ProfileModel> GetAllProfile();
        ProfileModel GetProfile(string id);
        bool AddProfile(ProfileModel userModel);

        List<FileModel> GetAllFile();
        FileModel GetFile(string filename);
        bool AddFile(FileModel fileModel);
    }
}
