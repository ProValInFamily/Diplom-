using Diplom.Base;
using System.Windows;

namespace Diplom.Infrastructures
{
    public class WindowModel<T> where T : BaseViewModel
    {
        public Window Window { get; set; }
        public T ViewModel { get; set; }
    }
}
