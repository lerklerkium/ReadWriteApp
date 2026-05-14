using System;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class MoveBookWindow : Window
    {
        private int bookId;
        private string currentStatus;

        public MoveBookWindow(int bookId, string currentStatus)
        {
            InitializeComponent();
            this.bookId = bookId;
            this.currentStatus = currentStatus;

            CreateMoveButtons();
        }

        private void CreateMoveButtons()
        {
            string[] allStatuses = new string[]
            {
                ReadingListStatusNames.Planned,
                ReadingListStatusNames.Reading,
                ReadingListStatusNames.Completed,
                ReadingListStatusNames.Abandoned
            };

            foreach (var status in allStatuses)
            {
                if (status != currentStatus)
                {
                    var button = new Button
                    {
                        Content = $"Переместить в '{status}'",
                        Style = (Style)FindResource("PrimaryButtonStyle"),
                        Height = 40,
                        Margin = new Thickness(0, 5, 0, 5),
                        Tag = status
                    };
                    button.Click += MoveToStatusButton_Click;
                    MoveButtonsPanel.Children.Add(button);
                }
            }
        }

        private async void MoveToStatusButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string newStatus)
            {
                try
                {
                    using (var readingListService = new ReadingListService())
                    {
                        var result = await readingListService.AddToReadingListAsync(
                            SessionManager.GetUserId(),
                            bookId,
                            newStatus);

                        if (result.Success)
                        {
                            MessageBox.Show($"Книга перемещена в список '{newStatus}'",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            DialogResult = true;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show(result.Error ?? "Ошибка при перемещении книги",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Ошибка при перемещении книги", ex);
                    MessageBox.Show("Произошла ошибка при перемещении книги",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void RemoveButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите удалить книгу из списка чтения?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var readingListService = new ReadingListService())
                    {
                        bool success = await readingListService.RemoveFromReadingListAsync(
                            SessionManager.GetUserId(),
                            bookId);

                        if (success)
                        {
                            MessageBox.Show("Книга удалена из списка чтения",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            DialogResult = true;
                            Close();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось удалить книгу из списка",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Ошибка при удалении книги из списка", ex);
                    MessageBox.Show("Произошла ошибка при удалении книги из списка",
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