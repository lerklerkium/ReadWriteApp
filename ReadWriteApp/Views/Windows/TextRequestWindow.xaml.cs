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
            Unfreeze,
            BookUnfreeze  // Новый тип
        }

        private RequestType requestType;
        private int? bookId = null;

        public TextRequestWindow(string title, string description, RequestType type, int? bookId = null)
        {
            InitializeComponent();
            TitleTextBlock.Text = title;
            DescriptionTextBlock.Text = description;
            requestType = type;
            this.bookId = bookId;
        }

        private async void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            string requestText = RequestTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(requestText))
            {
                MessageBox.Show("Текст заявки не может быть пустым", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            List<string> errors = new List<string>();

            try
            {
                bool success = false;

                if (requestType == RequestType.AuthorRole)
                {
                    using (var userService = new UserService())
                    {
                        var request = await userService.CreateAuthorRoleRequestAsync(SessionManager.GetUserId(), requestText, errors);
                        success = request != null;
                    }
                }
                else if (requestType == RequestType.Unfreeze)
                {
                    using (var userService = new UserService())
                    {
                        var request = await userService.CreateUnfreezeRequestAsync(SessionManager.GetUserId(), requestText, errors);
                        success = request != null;
                    }
                }
                else if (requestType == RequestType.BookUnfreeze && bookId.HasValue)
                {
                    using (var bookService = new BookService())
                    {
                        var book = await bookService.GetBookByIdAsync(bookId.Value);
                        if (book != null)
                        {
                            using (var requestService = new BookUnfreezeRequestService())
                            {
                                var req = await requestService.CreateBookUnfreezeRequestAsync(
                                    SessionManager.GetUserId(),
                                    bookId.Value,
                                    book.Title,
                                    requestText,
                                    errors);
                                success = req != null;
                            }
                        }
                        else
                        {
                            errors.Add("Книга не найдена");
                        }
                    }
                }

                if (success)
                {
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show(string.Join("\n", errors), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при отправке заявки", ex);
                MessageBox.Show("Произошла ошибка при отправке заявки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
