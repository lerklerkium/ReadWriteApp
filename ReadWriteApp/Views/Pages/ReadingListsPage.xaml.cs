using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using ReadWriteApp.Services;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views.Pages
{
    public partial class ReadingListsPage : Page
    {
        private string currentStatus = ReadingListStatusNames.Planned;
        private List<int> selectedGenreIds = new List<int>();
        private string searchQuery = "";

        public ReadingListsPage()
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
                string sortBy = "title";
                bool descending = false;

                if (SortComboBox.SelectedItem is ComboBoxItem selectedItem)
                {
                    string tag = selectedItem.Tag?.ToString();
                    if (tag != null)
                    {
                        var parts = tag.Split('_');
                        sortBy = parts[0];
                        descending = parts.Length > 1 && parts[1] == "desc";
                    }
                }

                using (var readingListService = new ReadingListService())
                {
                    var books = await readingListService.GetBooksInReadingListAsync(
                        SessionManager.GetUserId(),
                        currentStatus,
                        searchQuery: searchQuery,
                        genreIds: selectedGenreIds.Count > 0 ? selectedGenreIds : null,
                        sortBy: sortBy,
                        descending: descending
                    );

                    BooksItemsControl.ItemsSource = books;

                    if (books.Count == 0)
                    {
                        EmptyListTextBlock.Visibility = Visibility.Visible;
                        BooksItemsControl.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        EmptyListTextBlock.Visibility = Visibility.Collapsed;
                        BooksItemsControl.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке списка чтения", ex);
                MessageBox.Show("Ошибка при загрузке списка чтения",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void StatusTabButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string status)
            {
                PlannedTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                ReadingTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                CompletedTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                AbandonedTabButton.Style = (Style)FindResource("SecondaryButtonStyle");

                button.Style = (Style)FindResource("PrimaryButtonStyle");

                currentStatus = status;
                await LoadBooks();
            }
        }

        private async void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            searchQuery = SearchTextBox.Text.Trim();
            await LoadBooks();
        }

        private async void FilterChanged(object sender, SelectionChangedEventArgs e)
        {
            await LoadBooks();
        }

        private void GenreFilterButton_Click(object sender, RoutedEventArgs e)
        {
            var genreFilterWindow = new GenreFilterWindow(selectedGenreIds);
            if (genreFilterWindow.ShowDialog() == true)
            {
                selectedGenreIds = genreFilterWindow.SelectedGenreIds;
                _ = LoadBooks();
            }
        }

        private async void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            searchQuery = "";
            selectedGenreIds.Clear();
            SortComboBox.SelectedIndex = 0;
            await LoadBooks();
        }

        private void BookCard_Click(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is BookDTO book)
            {
                NavigationService?.Navigate(new BookDetailPage(book.BookId));
            }
        }

        private void MoveBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (sender is Button button && button.Tag is int bookId)
            {
                var moveWindow = new MoveBookWindow(bookId, currentStatus);
                if (moveWindow.ShowDialog() == true)
                {
                    _ = LoadBooks();
                }
            }

            e.Handled = true;
        }
    }
}
