using Diplom.Base;
using Diplom.Infrastructures;
using Diplom.View;
using Diplom.ViewModel;
using Diplom.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Controls;
using Diplom.Model.Services;
using Diplom.Infrastructure;
using Diplom.Interface;

namespace Diplom.Models.Service
{
    public class WindowsService
    {
        #region Variables
        private static readonly WindowsService _instance = new WindowsService(new DatabaseService(new ApplicationContext()));

        private WindowModel<AdminWindowViewModel> _admin = new WindowModel<AdminWindowViewModel>();
        private WindowModel<UserWindowViewModel> _user = new WindowModel<UserWindowViewModel>();
        private WindowModel<LoginViewModel> _autorization = new WindowModel<LoginViewModel>();
   
        //private WindowModel<FilesWindowViewModel> _files = new WindowModel<FilesWindowViewModel>();
        private WindowModel<CalculateWindowViewModel> _calculate = new WindowModel<CalculateWindowViewModel>();
        private WindowModel<AcceptsWindowViewModel> _accept = new WindowModel<AcceptsWindowViewModel>();

        private readonly List<UserControlModel<BaseViewModel>> _views = new List<UserControlModel<BaseViewModel>>();
        private readonly List<WindowModel<WindowBaseViewModel>> _windows = new List<WindowModel<WindowBaseViewModel>>();
        #endregion

        public static WindowsService Instance => _instance;

        private readonly IDatabaseService _databaseService;

        WindowsService(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            //_files.ViewModel = new FilesWindowViewModel();
            //_files.Window = new FilesWindowView { DataContext = _files.ViewModel };
            //_windows.Add(new WindowModel<WindowBaseViewModel> { Window = _files.Window, ViewModel = _files.ViewModel });

            //_calculate.ViewModel = new CalculateWindowViewModel();
            //_calculate.Window = new CalculateWindowView { DataContext = _calculate.ViewModel };
            //_windows.Add(new WindowModel<WindowBaseViewModel> { Window = _calculate.Window, ViewModel = _calculate.ViewModel });

            //_fillingforms.ViewModel = new FillingFormsWindowViewModel();
            //_fillingforms.Window = new ApplicationsWindowView { DataContext = _fillingforms.ViewModel };

            //_accept.ViewModel = new AcceptsWindowViewModel();
            //_accept.Window = new AcceptsWindowView { DataContext = _accept.ViewModel };
            //_windows.Add(new WindowModel<WindowBaseViewModel> { Window = _accept.Window, ViewModel = _accept.ViewModel });

            #region правильный вариант
            _user.ViewModel = new UserWindowViewModel();
            _user.Window = new UserWindowView { DataContext = _user.ViewModel };
            _windows.Add(new WindowModel<WindowBaseViewModel> { Window = _user.Window, ViewModel = _user.ViewModel });
            #endregion

            _admin.ViewModel = new AdminWindowViewModel();
            _admin.Window = new AdminWindowView { DataContext = _admin.ViewModel };
            _windows.Add(new WindowModel<WindowBaseViewModel> { Window = _admin.Window, ViewModel = _admin.ViewModel });

            _autorization.ViewModel = new LoginViewModel(databaseService);
            _autorization.Window = new LoginView { DataContext = _autorization.ViewModel };
            _windows.Add(new WindowModel<WindowBaseViewModel> { Window = _autorization.Window, ViewModel = _autorization.ViewModel });

            Initialization();
        }

        private void Initialization()
        {
            var viewAssembly = Assembly.GetExecutingAssembly();
            var viewModelAssembly = Assembly.GetExecutingAssembly();

            var viewTypes = viewAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(UserControl)))
                .ToList();

            var viewModelTypes = viewModelAssembly.GetTypes()
                .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(BaseViewModel)))
                .ToDictionary(vm => vm.Name.Replace("ViewModel", ""), vm => vm);

            foreach (var viewType in viewTypes)
            {
                string viewName = viewType.Name.Replace("View", "");
                Type viewModelType;

                if (viewModelTypes.TryGetValue(viewName, out viewModelType))
                {
                    MethodInfo createViewMethod = GetType().GetMethod("CreateView")?.MakeGenericMethod(viewType, viewModelType);
                    createViewMethod?.Invoke(this, null);
                }
            }
        }

        public void CreateView<TView, TViewModel>()
            where TView : UserControl, new()
            where TViewModel : BaseViewModel, new()
        {
            var viewModel = new TViewModel();
            var view = new TView { DataContext = viewModel };
            _views.Add(new UserControlModel<BaseViewModel> { View = view, ViewModel = viewModel });
        }

        public void ShowAdmin() => _admin.Window.Show();
        public void ShowAutorization() => _autorization.Window.Show();
        public void CloseAutorization() => _autorization.Window.Close();
        public void ShowUser() => _user.Window.Show();

#region это надо для того, чтоб он внутри юзерконтрола октрывал юзер контрол
        public UserControlModel<BaseViewModel> GetView<TCurrentView>() where TCurrentView : BaseViewModel, new()
        {
            var typeCurrentView = typeof(TCurrentView);
            var userControl = _views.FirstOrDefault(p => p.View.GetType() == Type.GetType($"{typeCurrentView.Namespace.Replace("ViewModel", "View")}.{typeCurrentView.Name.Replace("ViewModel", "View")}"));
            if (userControl.ViewModel == null)
            {
                userControl.ViewModel = Activator.CreateInstance(typeCurrentView) as TCurrentView;
                userControl.View.DataContext = userControl.ViewModel;
            }
            return userControl;
        }
        #endregion

        public void ShowView<TWindow, TCurrentView>() 
            where TWindow : WindowBaseViewModel, new()
            where TCurrentView : BaseViewModel, new()
        {
            var typeWindow = typeof(TWindow);
            var typeCurrentView = typeof(TCurrentView);

            var window = _windows.FirstOrDefault(p => p.ViewModel.GetType() == typeWindow);
            if (window == null) return;

            if (window.ViewModel.CurrentView?.ViewModel.GetType() == typeCurrentView) return;
            var userControl = _views.FirstOrDefault(p => p.View.GetType() == Type.GetType($"{typeCurrentView.Namespace.Replace("ViewModel", "View")}.{typeCurrentView.Name.Replace("ViewModel", "View")}"));
            
            if (userControl.ViewModel == null)
            {
                userControl.ViewModel = Activator.CreateInstance(typeCurrentView) as TCurrentView;
                userControl.View.DataContext = userControl.ViewModel;
            }
            var view = _views.FirstOrDefault(p => p.View.GetType() == window.ViewModel.CurrentView?.View.GetType());
            if (view != null) view.ViewModel = null;
            window.ViewModel.CurrentView = userControl;
        }

        public void ShowViewUserControl<TViewModel>() where TViewModel : BaseViewModel, new()
        {
            var type = typeof(TViewModel);
            if (_calculate.ViewModel.CurrentView.ViewModel.GetType() == type) return;
            var userControl = _views.FirstOrDefault(p => p.View.GetType() == Type.GetType($"{type.Namespace.Replace("Control", "View")}.{type.Name.Replace("Control", "View")}"));
            if (userControl.ViewModel == null)
            {
                userControl.ViewModel = Activator.CreateInstance(type) as TViewModel;
                userControl.View.DataContext = userControl.ViewModel;
            }
            var view = _views.FirstOrDefault(p => p.View.GetType() == _calculate.ViewModel.CurrentView.View.GetType());
            if (view != null) view.ViewModel = null;
            _calculate.ViewModel.CurrentView = userControl;
        }
    }
}
