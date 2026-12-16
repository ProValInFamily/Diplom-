using Diplom.Base;
using System.Windows.Controls;

namespace Diplom.Infrastructures
{
    public class UserControlModel<T> where T : BaseViewModel, new()
    {
        public UserControl View { get; set; }
        public T ViewModel { get; set; }
    }
}
