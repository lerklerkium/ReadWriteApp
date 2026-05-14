using System;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var user = SessionManager.CurrentUser;

            if (user != null)
            {
                LoginTextBlock.Text = user.Login;
                DisplayNameTextBlock.Text = user.DisplayName;
                EmailTextBlock.Text = user.Email;
                RoleTextBlock.Text = user.Role?.RoleName ?? "Неизвестно";
                RegistrationDateTextBlock.Text = user.RegistrationDate.ToString("dd.MM.yyyy");

                if (user.IsFrozen)
                {
                    FrozenWarningBorder.Visibility = Visibility.Visible;
                }

                if (user.Role?.RoleName == RoleNames.Reader && !user.IsFrozen)
                {
                    AuthorRequestButton.Visibility = Visibility.Visible;
                }
            }

            await LoadMyReviews();
        }

        private async System.Threading.Tasks.Task LoadMyReviews()
        {
            try
            {
                using (var reviewService = new ReviewService())
                {
                    var reviews = await reviewService.GetReviewsByUserAsync(SessionManager.GetUserId());

                    if (reviews.Count > 0)
                    {
                        MyReviewsItemsControl.ItemsSource = reviews;
                        NoReviewsTextBlock.Visibility = Visibility.Collapsed;
                    }
                    else
                    {
                        MyReviewsItemsControl.ItemsSource = null;
                        NoReviewsTextBlock.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке отзывов пользователя", ex);
            }
        }

        private void AuthorRequestButton_Click(object sender, RoutedEventArgs e)
        {
            var requestWindow = new TextRequestWindow(
                "Заявка на роль автора",
                "Расскажите, почему вы хотите стать автором:",
                TextRequestWindow.RequestType.AuthorRole
            );

            if (requestWindow.ShowDialog() == true)
            {
                MessageBox.Show("Ваша заявка отправлена на рассмотрение",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void UnfreezeRequestButton_Click(object sender, RoutedEventArgs e)
        {
            var requestWindow = new TextRequestWindow(
                "Заявка на разморозку",
                "Опишите причину, по которой ваш аккаунт должен быть разморожен:",
                TextRequestWindow.RequestType.Unfreeze
            );

            if (requestWindow.ShowDialog() == true)
            {
                MessageBox.Show("Ваша заявка отправлена на рассмотрение",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async void DeleteMyReviewButton_Click(object sender, RoutedEventArgs e)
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
                                SessionManager.GetUserId());

                            if (success)
                            {
                                MessageBox.Show("Отзыв удалён",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                                await LoadMyReviews();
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
    }
}
