using System;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class ChangeRoleWindow : Window
    {
        private int userId;

        public ChangeRoleWindow(int userId)
        {
            InitializeComponent();
            this.userId = userId;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var adminService = new AdminService())
                {
                    var roles = await adminService.GetAllRolesAsync();

                    foreach (var role in roles)
                    {
                        var button = new Button
                        {
                            Content = role.RoleName,
                            Style = (Style)FindResource("PrimaryButtonStyle"),
                            Height = 40,
                            Margin = new Thickness(0, 5, 0, 5),
                            Tag = role.RoleId
                        };
                        button.Click += RoleButton_Click;
                        RoleButtonsPanel.Children.Add(button);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке ролей", ex);
                MessageBox.Show("Ошибка при загрузке списка ролей",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Close();
            }
        }

        private async void RoleButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int roleId)
            {
                try
                {
                    using (var adminService = new AdminService())
                    {
                        bool success = await adminService.ChangeUserRoleAsync(userId, roleId);

                        if (success)
                        {
                            MessageBox.Show("Роль успешно изменена",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            DialogResult = true;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось изменить роль",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Ошибка при изменении роли", ex);
                    MessageBox.Show("Произошла ошибка при изменении роли",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
