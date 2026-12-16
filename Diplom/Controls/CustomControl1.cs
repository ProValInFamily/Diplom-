using System.Windows;
using System.Windows.Controls;

namespace Diplom.Controls
{
    public class CustomControl1 : Control
    {
        private PasswordBox _passwordBox;

        static CustomControl1()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(CustomControl1), new FrameworkPropertyMetadata(typeof(CustomControl1)));
        }

        public static readonly DependencyProperty PasswordProperty =
           DependencyProperty.Register(nameof(Password), typeof(string), typeof(CustomControl1), new FrameworkPropertyMetadata("", FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnPasswordPropertyChanged));
        
        //
        public static readonly DependencyProperty CornerRadiusProperty =
           DependencyProperty.Register(nameof(CornerRadius), typeof(CornerRadius), typeof(CustomControl1), new PropertyMetadata(new CornerRadius(5)));

        public CornerRadius CornerRadius
        {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }
        //

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _passwordBox = GetTemplateChild("PART_PasswordBox") as PasswordBox;

            if (_passwordBox != null)
            {
                _passwordBox.PasswordChanged += PasswordBox_PasswordChanged;
                _passwordBox.Password = Password;
            }
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (_passwordBox != null && Password != _passwordBox.Password) Password = _passwordBox.Password;
        }

        private static void OnPasswordPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            CustomControl1 bindablePasswordBox = d as CustomControl1;
            if (bindablePasswordBox != null && bindablePasswordBox._passwordBox != null)
            {
                string newPassword = (string)e.NewValue;
                if (bindablePasswordBox._passwordBox.Password != newPassword) bindablePasswordBox._passwordBox.Password = newPassword;
            }
        }

        public string Password
        {
            get { return (string)GetValue(PasswordProperty); }
            set { SetValue(PasswordProperty, value); }
        }

    }
}
