using System;
using System.Windows;
using ReadWriteApp.Services;
using ReadWriteApp.Validators;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class ChangePasswordWindow : Window
    {
        private int userId;

        public ChangePasswordWindow(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = NewPasswordBox.Password;

            string error = PasswordValidator.GetPasswordValidationError(newPassword);
            if (error != null)
            {
                MessageBox.Show(error, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var adminService = new AdminService())
                {
                    bool success = await adminService.ChangeUserPasswordAsync(userId, newPassword);

                    if (success)
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось изменить пароль",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при изменении пароля", ex);
                MessageBox.Show("Произошла ошибка при изменении пароля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
