using System;
using System.Collections.Generic;
using System.Windows;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class TextRequestWindow : Window
    {
        public enum RequestType
        {
            AuthorRole,
            Unfreeze
        }

        private RequestType requestType;

        public TextRequestWindow(string title, string description, RequestType type)
        {
            InitializeComponent();

            TitleTextBlock.Text = title;
            DescriptionTextBlock.Text = description;
            requestType = type;
        }

        private async void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string requestText = RequestTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(requestText))
            {
                MessageBox.Show("Текст заявки не может быть пустым",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<string> errors = new List<string>();

            try
            {
                using (var userService = new UserService())
                {
                    bool success = false;

                    if (requestType == RequestType.AuthorRole)
                    {
                        var request = await userService.CreateAuthorRoleRequestAsync(
                            SessionManager.GetUserId(),
                            requestText,
                            errors);
                        success = request != null;
                    }
                    else if (requestType == RequestType.Unfreeze)
                    {
                        var request = await userService.CreateUnfreezeRequestAsync(
                            SessionManager.GetUserId(),
                            requestText,
                            errors);
                        success = request != null;
                    }

                    if (success)
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        MessageBox.Show(string.Join("\n", errors),
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при отправке заявки", ex);
                MessageBox.Show("Произошла ошибка при отправке заявки",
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
