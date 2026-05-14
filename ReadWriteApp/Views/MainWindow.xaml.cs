using System;
using System.Windows;
using ReadWriteApp.Helpers;
using ReadWriteApp.Views.Pages;

namespace ReadWriteApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!SessionManager.IsLoggedIn || SessionManager.CurrentUser == null)
                {
                    MessageBox.Show("Ошибка: пользователь не авторизован",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                    LoginWindow loginWindow = new LoginWindow();
                    loginWindow.Show();
                    this.Close();
                    return;
                }

                if (SessionManager.IsAdmin())
                {
                    AdminButton.Visibility = Visibility.Visible;
                }

                if (SessionManager.IsAuthor())
                {
                    AuthorButton.Visibility = Visibility.Visible;
                }

                if (SessionManager.IsFrozen())
                {
                    FrozenWarningButton.Visibility = Visibility.Visible;
                }

                MainFrame.Navigate(new CatalogPage());
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке главного окна", ex);
                MessageBox.Show($"Ошибка при загрузке главного окна: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }

        private void CatalogButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MainFrame.Navigate(new CatalogPage());
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при открытии каталога", ex);
                MessageBox.Show("Ошибка при открытии каталога",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ReadingListsButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MainFrame.Navigate(new ReadingListsPage());
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при открытии списков чтения", ex);
                MessageBox.Show("Ошибка при открытии списков чтения",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AdminButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!SessionManager.IsAdmin())
                {
                    MessageBox.Show("У вас нет прав доступа к этому разделу",
                        "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MainFrame.Navigate(new AdminPage());
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при открытии панели администратора", ex);
                MessageBox.Show("Ошибка при открытии панели администратора",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AuthorButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!SessionManager.IsAuthor())
                {
                    MessageBox.Show("У вас нет прав доступа к этому разделу",
                        "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                MainFrame.Navigate(new AuthorPage());
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при открытии страницы автора", ex);
                MessageBox.Show("Ошибка при открытии страницы автора",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FrozenWarningButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("ВАШ АККАУНТ ЗАМОРОЖЕН!\n\n" +
                "Вы нарушили правила платформы.\n" +
                "Вы не можете выполнять действия до разморозки.\n" +
                "Подайте заявку на разморозку в разделе 'Профиль'.",
                "ПРЕДУПРЕЖДЕНИЕ", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                MainFrame.Navigate(new ProfilePage());
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при открытии профиля", ex);
                MessageBox.Show("Ошибка при открытии профиля",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите выйти?",
                "Выход", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                SessionManager.Logout();

                LoginWindow loginWindow = new LoginWindow();
                loginWindow.Show();
                this.Close();
            }
        }
    }
}