using System;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views.Pages
{
    public partial class AuthorPage : Page
    {
        private bool showingFrozen = false;

        public AuthorPage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadBooks();
        }

        private async System.Threading.Tasks.Task LoadBooks()
        {
            try
            {
                using (var bookService = new BookService())
                {
                    var books = await bookService.GetBooksByAuthorAsync(
                        SessionManager.GetUserId(),
                        includeFrozen: true);

                    var filteredBooks = showingFrozen
                        ? books.FindAll(b => b.IsFrozen)
                        : books.FindAll(b => !b.IsFrozen);

                    if (filteredBooks.Count > 0)
                    {
                        BooksItemsControl.ItemsSource = filteredBooks;
                        BooksItemsControl.Visibility = Visibility.Visible;
                        NoBooksTextBlock.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        BooksItemsControl.ItemsSource = null;
                        BooksItemsControl.Visibility = Visibility.Collapsed;
                        NoBooksTextBlock.Visibility = Visibility.Visible;
                        NoBooksTextBlock.Text = showingFrozen
                            ? "У вас нет замороженных книг"
                            : "У вас пока нет книг";
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке книг автора", ex);
                MessageBox.Show("Ошибка при загрузке списка книг",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ActiveBooksButton_Click(object sender, RoutedEventArgs e)
        {
            showingFrozen = false;
            ActiveBooksButton.Style = (Style)FindResource("PrimaryButtonStyle");
            FrozenBooksButton.Style = (Style)FindResource("SecondaryButtonStyle");
            await LoadBooks();
        }

        private async void FrozenBooksButton_Click(object sender, RoutedEventArgs e)
        {
            showingFrozen = true;
            ActiveBooksButton.Style = (Style)FindResource("SecondaryButtonStyle");
            FrozenBooksButton.Style = (Style)FindResource("PrimaryButtonStyle");
            await LoadBooks();
        }

        private void AddBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var bookEditorWindow = new BookEditorWindow();
            if (bookEditorWindow.ShowDialog() == true)
            {
                _ = LoadBooks();
            }
        }

        private void EditBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (sender is Button button && button.Tag is int bookId)
            {
                var bookEditorWindow = new BookEditorWindow(bookId);
                if (bookEditorWindow.ShowDialog() == true)
                {
                    _ = LoadBooks();
                }
            }
        }
        private void DisputeFreezeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int bookId)
            {
                var disputeWindow = new TextRequestWindow(
                    "Оспорить заморозку книги",
                    "Опишите причину, по которой книга должна быть разморожена:",
                    TextRequestWindow.RequestType.BookUnfreeze,
                    bookId 
                );

                if (disputeWindow.ShowDialog() == true)
                {
                    MessageBox.Show("Ваша заявка на разморозку книги отправлена на рассмотрение",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}
