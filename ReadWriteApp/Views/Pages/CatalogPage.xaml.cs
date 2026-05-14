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
    public partial class CatalogPage : Page
    {
        private List<int> selectedGenreIds = new List<int>();
        private string searchQuery = "";

        public CatalogPage()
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

                using (var bookService = new BookService())
                {
                    var books = await bookService.GetBooksAsync(
                        searchQuery: searchQuery,
                        genreIds: selectedGenreIds.Count > 0 ? selectedGenreIds : null,
                        sortBy: sortBy,
                        descending: descending,
                        showFrozen: false
                    );

                    BooksItemsControl.ItemsSource = books;
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке каталога книг", ex);
                MessageBox.Show("Ошибка при загрузке каталога книг",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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

        private void AddToListButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (sender is Button button && button.Tag is int bookId)
            {
                var selectStatusWindow = new SelectReadingStatusWindow(bookId);
                selectStatusWindow.ShowDialog();
            }

            e.Handled = true;
        }
    }
}
