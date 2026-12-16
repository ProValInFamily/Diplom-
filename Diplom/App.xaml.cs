using Diplom.Models.Service;
using System.Windows;

namespace Diplom
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            WindowsService.Instance.ShowAutorization();
        }
    }
}
