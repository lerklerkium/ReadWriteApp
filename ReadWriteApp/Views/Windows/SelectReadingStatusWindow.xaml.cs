using ReadWriteApp.Helpers;
using ReadWriteApp.Services;
using System;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Views
{
    public partial class SelectReadingStatusWindow : Window
    {
        private int bookId;

        public SelectReadingStatusWindow(int bookId)
        {
            InitializeComponent();
            this.bookId = bookId;
        }

        private async void StatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string statusName)
            {
                try
                {
                    using (var readingListService = new ReadingListService())
                    {
                        var result = await readingListService.AddToReadingListAsync(
                            SessionManager.GetUserId(),
                            bookId,
                            statusName);

                        if (result.Success)
                        {
                            MessageBox.Show($"Книга добавлена в список '{statusName}'",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            Close();
                        }
                        else
                        {
                            MessageBox.Show(result.Error ?? "Ошибка при добавлении книги в список",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Ошибка при добавлении книги в список чтения", ex);
                    MessageBox.Show("Произошла ошибка при добавлении книги в список",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}