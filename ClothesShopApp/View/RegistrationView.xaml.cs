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
    /// Логика взаимодействия для RegistrationView.xaml
    /// </summary>
    public partial class RegistrationView : UserControl
    {
        public RegistrationView()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Передача паролей в команду регистрации
        /// </summary>
        private async void Register_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is not RegistrationViewModel viewModel)
                return;

            string password = PasswordInput.Password;

            string confirmPassword =
                ConfirmPasswordInput.Password;

            ClearPasswords();

            await viewModel.RegisterCommand.ExecuteAsync(
                (password, confirmPassword));
        }

        /// <summary>
        /// Очистка полей пароля
        /// </summary>
        private void ClearPasswords()
        {
            PasswordInput.Clear();

            ConfirmPasswordInput.Clear();
        }

        /// <summary>
        /// Очистка паролей при уходе со страницы
        /// </summary>
        private void UserControl_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            ClearPasswords();
        }
    }
}
