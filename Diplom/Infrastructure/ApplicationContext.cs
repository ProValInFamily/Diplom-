
using Diplom.Model;
using Diplom.Models;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Diplom.Infrastructure
{
    public class ApplicationContext : DbContext
    {
        public DbSet<UserModel> Users { get; set; } = null;
        public DbSet<LogModel> Logs { get; set; } = null;
        public DbSet<FileModel> Files { get; set; } = null;
        public DbSet<ApplicationModel> Applications { get; set; } = null;
        public DbSet<CustomersModel> Customers { get; set; } = null;

        public DbSet<ProfileModel> Profile { get; set; } = null;
        //public DbSet<User> Users => Set<User>();
        //public DbSet<Log> Logs => Set<Log>();
        //public DbSet<File> Files => Set<File>();
        //public DbSet<Application> Applications => Set<Application>();
        //public DbSet<Customers> Customers => Set<Customers>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=DiplomDB.db");
        }

    }
}
