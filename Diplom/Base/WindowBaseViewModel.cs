using Diplom.Infrastructures;

namespace Diplom.Base
{
    public class WindowBaseViewModel : BaseViewModel
    {
        UserControlModel<BaseViewModel> _currentView;
        public UserControlModel<BaseViewModel> CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged(nameof(CurrentView));
            }
        }
    }
}
