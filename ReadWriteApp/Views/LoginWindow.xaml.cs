using System;
using System.Collections.Generic;
using System.Windows;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class LoginWindow : Window
    {
        private bool isRegistrationMode = false;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void RegisterModeCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            isRegistrationMode = true;
            FormTitleTextBlock.Text = "Регистрация";
            SubmitButton.Content = "Зарегистрироваться";
            EmailLabel.Visibility = Visibility.Visible;
            EmailTextBox.Visibility = Visibility.Visible;
        }

        private void RegisterModeCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            isRegistrationMode = false;
            FormTitleTextBlock.Text = "Авторизация";
            SubmitButton.Content = "Войти";
            EmailLabel.Visibility = Visibility.Collapsed;
            EmailTextBox.Visibility = Visibility.Collapsed;
        }

        private async void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string password = PasswordBox.Password;

            List<string> errors = new List<string>();

            using (var authService = new AuthenticationService())
            {
                if (isRegistrationMode)
                {
                    // регистрация
                    var user = await authService.RegisterAsync(login, email, password, login, errors);

                    if (user != null)
                    {
                        MessageBox.Show(SuccessMessages.RegisterSuccess,
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        SessionManager.CurrentUser = user;
                        OpenMainWindow();
                    }
                    else
                    {
                        ShowErrors(errors);
                    }
                }
                else
                {
                    // авторизация
                    var user = await authService.LoginAsync(login, password, errors);

                    if (user != null)
                    {
                        SessionManager.CurrentUser = user;
                        OpenMainWindow();
                    }
                    else
                    {
                        ShowErrors(errors);
                    }
                }
            }
        }

        private void ShowErrors(List<string> errors)
        {
            if (errors.Count > 0)
            {
                string errorMessage = string.Join("\n", errors);
                MessageBox.Show(errorMessage, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenMainWindow()
        {
            string exePath = System.AppDomain.CurrentDomain.BaseDirectory;
            string workingDir = System.IO.Directory.GetCurrentDirectory();

            System.Diagnostics.Debug.WriteLine($"EXE: {exePath}");
            System.Diagnostics.Debug.WriteLine($"WORKING DIR: {workingDir}");
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}
