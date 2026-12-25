using ClothesShopApp.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ClothesShopApp.View
{
    /// <summary>
    /// Логика взаимодействия для LoginView.xaml
    /// </summary>
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Обработка изменения пароля
        /// </summary>
        private void PasswordInput_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (PasswordPlaceholder == null) { return; }

            using var password = PasswordInput.SecurePassword;

            PasswordPlaceholder.Visibility = password.Length == 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Передача пароля в команду авторизации
        /// </summary>
        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not LoginViewModel viewModel) { return; }

            string password = PasswordInput.Password;

            PasswordInput.Clear();

            await viewModel.LoginCommand.ExecuteAsync(password);
        }

        /// <summary>
        /// Очистка пароля при уходе со страницы
        /// </summary>
        private void UserControl_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            PasswordInput.Clear();
        }
    }
}
