using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views.Pages
{
    public class ReviewDisplayDTO : ReviewDTO
    {
        public bool CanDelete { get; set; }
    }

    public partial class BookDetailPage : Page
    {
        private int bookId;
        private BookDTO currentBook;

        public BookDetailPage(int bookId)
        {
            InitializeComponent();
            this.bookId = bookId;
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadBookDetails();
            await LoadReviews();

            if (SessionManager.IsAdmin())
            {
                AdminActionsPanel.Visibility = Visibility.Visible;
            }

            if (SessionManager.IsFrozen())
            {
                AddReviewBorder.Visibility = Visibility.Collapsed;
            }
        }

        private async System.Threading.Tasks.Task LoadBookDetails()
        {
            try
            {
                using (var bookService = new BookService())
                {
                    currentBook = await bookService.GetBookByIdAsync(bookId);

                    if (currentBook != null)
                    {
                        TitleTextBlock.Text = currentBook.Title;
                        AuthorTextBlock.Text = currentBook.AuthorName;
                        RatingTextBlock.Text = $"{currentBook.AverageRating:F1}/10";
                        DescriptionTextBlock.Text = currentBook.Description ?? "Описание отсутствует";
                        BookTextBlock.Text = currentBook.TextContent ?? "Текст книги недоступен";

                        if (!string.IsNullOrEmpty(currentBook.CoverImagePath))
                        {
                            CoverImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(currentBook.CoverImagePath, UriKind.RelativeOrAbsolute));
                        }

                        GenresItemsControl.ItemsSource = currentBook.Genres;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при загрузке деталей книги {bookId}", ex);
                MessageBox.Show("Ошибка при загрузке информации о книге",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async System.Threading.Tasks.Task LoadReviews()
        {
            try
            {
                using (var reviewService = new ReviewService())
                {
                    var reviews = await reviewService.GetReviewsForBookAsync(bookId);

                    if (reviews.Count > 0)
                    {
                        var displayReviews = reviews.Select(r => new ReviewDisplayDTO
                        {
                            ReviewId = r.ReviewId,
                            BookId = r.BookId,
                            BookTitle = r.BookTitle,
                            UserId = r.UserId,
                            UserDisplayName = r.UserDisplayName,
                            ReviewText = r.ReviewText,
                            Rating = r.Rating,
                            CreatedDate = r.CreatedDate,
                            CanDelete = r.UserId == SessionManager.GetUserId() || SessionManager.IsAdmin()
                        }).ToList();

                        ReviewsItemsControl.ItemsSource = displayReviews;
                        NoReviewsTextBlock.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        ReviewsItemsControl.ItemsSource = null;
                        NoReviewsTextBlock.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при загрузке отзывов для книги {bookId}", ex);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

        private void ReadButton_Click(object sender, RoutedEventArgs e)
        {
            if (BookTextBorder.Visibility == Visibility.Collapsed)
            {
                BookTextBorder.Visibility = Visibility.Visible;
                ReadButton.Content = "Скрыть текст";
            }
            else
            {
                BookTextBorder.Visibility = Visibility.Collapsed;
                ReadButton.Content = "Читать текст";
            }
        }

        private void HideTextButton_Click(object sender, RoutedEventArgs e)
        {
            BookTextBorder.Visibility = Visibility.Collapsed;
            ReadButton.Content = "Читать текст";
        }

        private void AddToListButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var selectStatusWindow = new SelectReadingStatusWindow(bookId);
            selectStatusWindow.ShowDialog();
        }

        private void ComplainBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var complaintWindow = new ComplaintWindow(ComplaintWindow.ComplaintTarget.Book, bookId);
            complaintWindow.ShowDialog();
        }

        private async void SubmitReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string reviewText = ReviewTextBox.Text.Trim();
            int rating = int.Parse((RatingComboBox.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "10");

            List<string> errors = new List<string>();

            try
            {
                using (var reviewService = new ReviewService())
                {
                    var review = await reviewService.CreateReviewAsync(
                        SessionManager.GetUserId(),
                        bookId,
                        reviewText,
                        rating,
                        errors);

                    if (review != null)
                    {
                        MessageBox.Show(SuccessMessages.ReviewCreated,
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        ReviewTextBox.Clear();
                        await LoadReviews();
                        await LoadBookDetails();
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
                AppLogger.LogError("Ошибка при создании отзыва", ex);
                MessageBox.Show("Произошла ошибка при отправке отзыва",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void DeleteReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int reviewId)
            {
                var result = MessageBox.Show("Вы действительно хотите удалить этот отзыв?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var reviewService = new ReviewService())
                        {
                            bool success = await reviewService.DeleteReviewAsync(
                                reviewId,
                                SessionManager.GetUserId(),
                                SessionManager.IsAdmin());

                            if (success)
                            {
                                MessageBox.Show("Отзыв удалён",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                                await LoadReviews();
                                await LoadBookDetails();
                            }
                            else
                            {
                                MessageBox.Show("Не удалось удалить отзыв",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        AppLogger.LogError("Ошибка при удалении отзыва", ex);
                        MessageBox.Show("Произошла ошибка при удалении отзыва",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ComplainReviewButton_Click(object sender, RoutedEventArgs e)
        {
            if (SessionManager.IsFrozen())
            {
                MessageBox.Show("Ваш аккаунт заморожен. Вы не можете выполнять это действие.",
                    "Доступ запрещён", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (sender is Button button && button.Tag is int reviewId)
            {
                var complaintWindow = new ComplaintWindow(ComplaintWindow.ComplaintTarget.Review, reviewId);
                complaintWindow.ShowDialog();
            }
        }

        private async void FreezeBookButton_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("Вы действительно хотите заморозить эту книгу?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var bookService = new BookService())
                    {
                        bool success = await bookService.SetBookFrozenStatusAsync(bookId, true);

                        if (success)
                        {
                            MessageBox.Show("Книга заморожена",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            NavigationService?.GoBack();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось заморозить книгу",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError("Ошибка при заморозке книги", ex);
                    MessageBox.Show("Произошла ошибка при заморозке книги",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
