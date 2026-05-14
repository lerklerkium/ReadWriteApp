using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using ReadWriteApp.Services;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class BookEditorWindow : Window
    {
        private int? bookId;
        private List<int> selectedGenreIds = new List<int>();
        private string coverImagePath = null;

        public BookEditorWindow(int? bookId = null)
        {
            InitializeComponent();
            this.bookId = bookId;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (bookId.HasValue)
            {
                TitleTextBlock.Text = "Редактирование книги";
                SaveButton.Content = "Сохранить изменения";

                try
                {
                    using (var bookService = new BookService())
                    {
                        var book = await bookService.GetBookByIdAsync(bookId.Value);

                        if (book != null)
                        {
                            BookTitleTextBox.Text = book.Title;
                            DescriptionTextBox.Text = book.Description;
                            BookTextTextBox.Text = book.TextContent;
                            coverImagePath = book.CoverImagePath;

                            if (!string.IsNullOrEmpty(coverImagePath))
                            {
                                CoverFileNameTextBlock.Text = Path.GetFileName(coverImagePath);
                            }

                            selectedGenreIds = book.Genres?.Select(g => g.GenreId).ToList() ?? new List<int>();
                            UpdateSelectedGenresText();
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError($"Ошибка при загрузке данных книги {bookId}", ex);
                    MessageBox.Show("Ошибка при загрузке данных книги",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Close();
                }
            }
        }

        private void SelectGenresButton_Click(object sender, RoutedEventArgs e)
        {
            var genreFilterWindow = new GenreFilterWindow(selectedGenreIds);
            if (genreFilterWindow.ShowDialog() == true)
            {
                selectedGenreIds = genreFilterWindow.SelectedGenreIds;
                UpdateSelectedGenresText();
            }
        }

        private void UpdateSelectedGenresText()
        {
            if (selectedGenreIds.Count > 0)
            {
                SelectedGenresTextBlock.Text = $"Выбрано жанров: {selectedGenreIds.Count}";
                SelectedGenresTextBlock.Foreground = System.Windows.Media.Brushes.Black;
            }
            else
            {
                SelectedGenresTextBlock.Text = "Жанры не выбраны";
                SelectedGenresTextBlock.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }

        private void SelectCoverButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Title = "Выберите изображение обложки",
                Filter = "Image files (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                string sourceFile = openFileDialog.FileName;
                string fileName = Path.GetFileName(sourceFile);
                string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

                if (!Directory.Exists(dataFolder))
                {
                    Directory.CreateDirectory(dataFolder);
                }

                string destinationFile = Path.Combine(dataFolder, fileName);

                try
                {
                    File.Copy(sourceFile, destinationFile, true);
                    coverImagePath = $"./data/{fileName}";
                    CoverFileNameTextBlock.Text = fileName;
                    CoverFileNameTextBlock.Foreground = System.Windows.Media.Brushes.Black;
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Ошибка при копировании файла обложки", ex);
                    MessageBox.Show("Не удалось загрузить файл обложки",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string title = BookTitleTextBox.Text.Trim();
            string description = DescriptionTextBox.Text.Trim();
            string bookText = BookTextTextBox.Text.Trim();

            List<string> errors = new List<string>();

            try
            {
                using (var bookService = new BookService())
                {
                    bool success;

                    if (bookId.HasValue)
                    {
                        success = await bookService.UpdateBookAsync(
                            bookId.Value,
                            title,
                            description,
                            coverImagePath,
                            bookText,
                            selectedGenreIds,
                            errors
                        );
                    }
                    else
                    {
                        var book = await bookService.CreateBookAsync(
                            SessionManager.GetUserId(),
                            title,
                            description,
                            coverImagePath,
                            bookText,
                            selectedGenreIds,
                            errors
                        );

                        success = book != null;
                    }

                    if (success)
                    {
                        string message = bookId.HasValue
                            ? SuccessMessages.BookUpdated
                            : SuccessMessages.BookCreated;

                        MessageBox.Show(message,
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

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
                AppLogger.LogError("Ошибка при сохранении книги", ex);
                MessageBox.Show("Произошла ошибка при сохранении книги",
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
