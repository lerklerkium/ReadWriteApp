using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views.Pages
{
    public partial class AdminPage : Page
    {
        private string currentTab = "Complaints";

        public AdminPage()
        {
            InitializeComponent();
        }

        private async void Page_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadTabContent();
        }

        private async System.Threading.Tasks.Task LoadTabContent()
        {
            try
            {
                switch (currentTab)
                {
                    case "Complaints":
                        using (var complaintService = new ComplaintService())
                        {
                            var bookComplaints = await complaintService.GetAllBookComplaintsAsync();
                            var reviewComplaints = await complaintService.GetAllReviewComplaintsAsync();

                            BookComplaintsItemsControl.ItemsSource = bookComplaints;
                            ReviewComplaintsItemsControl.ItemsSource = reviewComplaints;
                        }
                        break;

                    case "BookUnfreezeRequests":
                        using (var bookUnfreezeService = new BookUnfreezeRequestService())
                        {
                            var requests = await bookUnfreezeService.GetPendingBookUnfreezeRequestsAsync();
                            BookUnfreezeRequestsItemsControl.ItemsSource = requests;

                            if (requests.Count == 0)
                            {
                                NoBookUnfreezeRequestsTextBlock.Visibility = Visibility.Visible;
                                BookUnfreezeRequestsItemsControl.Visibility = Visibility.Collapsed;
                            }
                            else
                            {
                                NoBookUnfreezeRequestsTextBlock.Visibility = Visibility.Collapsed;
                                BookUnfreezeRequestsItemsControl.Visibility = Visibility.Visible;
                            }
                        }
                        break;

                    case "UnfreezeRequests":
                        using (var adminService = new AdminService())
                        {
                            var requests = await adminService.GetPendingUnfreezeRequestsAsync();
                            UnfreezeRequestsItemsControl.ItemsSource = requests;
                        }
                        break;

                    case "AuthorRequests":
                        using (var adminService = new AdminService())
                        {
                            var requests = await adminService.GetPendingAuthorRequestsAsync();
                            AuthorRequestsItemsControl.ItemsSource = requests;
                        }
                        break;

                    case "FrozenBooks":
                        using (var adminService = new AdminService())
                        {
                            var books = await adminService.GetFrozenBooksAsync();
                            FrozenBooksItemsControl.ItemsSource = books;
                        }
                        break;

                    case "FrozenUsers":
                        using (var adminService = new AdminService())
                        {
                            var users = await adminService.GetFrozenUsersAsync();
                            FrozenUsersItemsControl.ItemsSource = users;
                        }
                        break;

                    case "AllUsers":
                        using (var adminService = new AdminService())
                        {
                            var users = await adminService.GetAllUsersAsync();
                            AllUsersItemsControl.ItemsSource = users;
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при загрузке содержимого вкладки {currentTab}", ex);
                MessageBox.Show("Ошибка при загрузке данных",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void TabButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string tab)
            {
                ComplaintsTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                BookUnfreezeRequestsTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                UnfreezeRequestsTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                AuthorRequestsTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                FrozenBooksTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                FrozenUsersTabButton.Style = (Style)FindResource("SecondaryButtonStyle");
                AllUsersTabButton.Style = (Style)FindResource("SecondaryButtonStyle");

                button.Style = (Style)FindResource("PrimaryButtonStyle");

                ComplaintsPanel.Visibility = Visibility.Collapsed;
                BookUnfreezeRequestsPanel.Visibility = Visibility.Collapsed;
                UnfreezeRequestsPanel.Visibility = Visibility.Collapsed;
                AuthorRequestsPanel.Visibility = Visibility.Collapsed;
                FrozenBooksPanel.Visibility = Visibility.Collapsed;
                FrozenUsersPanel.Visibility = Visibility.Collapsed;
                AllUsersPanel.Visibility = Visibility.Collapsed;

                currentTab = tab;
                switch (tab)
                {
                    case "Complaints":
                        ComplaintsPanel.Visibility = Visibility.Visible;
                        break;
                    case "BookUnfreezeRequests":
                        BookUnfreezeRequestsPanel.Visibility = Visibility.Visible;
                        break;
                    case "UnfreezeRequests":
                        UnfreezeRequestsPanel.Visibility = Visibility.Visible;
                        break;
                    case "AuthorRequests":
                        AuthorRequestsPanel.Visibility = Visibility.Visible;
                        break;
                    case "FrozenBooks":
                        FrozenBooksPanel.Visibility = Visibility.Visible;
                        break;
                    case "FrozenUsers":
                        FrozenUsersPanel.Visibility = Visibility.Visible;
                        break;
                    case "AllUsers":
                        AllUsersPanel.Visibility = Visibility.Visible;
                        break;
                }

                await LoadTabContent();
            }
        }

        private async void ApproveBookComplaintButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int complaintId)
            {
                await ProcessComplaint(complaintId, true, true);
            }
        }

        private async void RejectBookComplaintButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int complaintId)
            {
                await ProcessComplaint(complaintId, false, true);
            }
        }

        private async void ApproveReviewComplaintButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int complaintId)
            {
                await ProcessComplaint(complaintId, true, false);
            }
        }

        private async void RejectReviewComplaintButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int complaintId)
            {
                await ProcessComplaint(complaintId, false, false);
            }
        }

        private async System.Threading.Tasks.Task ProcessComplaint(int complaintId, bool approve, bool isBookComplaint)
        {
            try
            {
                using (var complaintService = new ComplaintService())
                {
                    bool success;
                    if (isBookComplaint)
                        success = await complaintService.ProcessBookComplaintAsync(complaintId, approve);
                    else
                        success = await complaintService.ProcessReviewComplaintAsync(complaintId, approve);

                    if (success)
                    {
                        string message = approve ? "Жалоба одобрена" : "Жалоба отклонена";
                        MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadTabContent();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обработать жалобу",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке жалобы {complaintId}", ex);
                MessageBox.Show("Произошла ошибка при обработке жалобы",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ApproveBookUnfreezeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                await ProcessBookUnfreezeRequest(requestId, true);
            }
        }

        private async void RejectBookUnfreezeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                await ProcessBookUnfreezeRequest(requestId, false);
            }
        }

        private async System.Threading.Tasks.Task ProcessBookUnfreezeRequest(int requestId, bool approve)
        {
            try
            {
                using (var bookUnfreezeService = new BookUnfreezeRequestService())
                {
                    bool success = await bookUnfreezeService.ProcessBookUnfreezeRequestAsync(requestId, approve);

                    if (success)
                    {
                        string message = approve
                            ? "Заявка одобрена, книга разморожена"
                            : "Заявка отклонена";
                        MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadTabContent();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обработать заявку",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке заявки на разморозку книги {requestId}", ex);
                MessageBox.Show("Произошла ошибка при обработке заявки",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ApproveUnfreezeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                await ProcessUnfreezeRequest(requestId, true);
            }
        }

        private async void RejectUnfreezeButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                await ProcessUnfreezeRequest(requestId, false);
            }
        }

        private async System.Threading.Tasks.Task ProcessUnfreezeRequest(int requestId, bool approve)
        {
            try
            {
                using (var adminService = new AdminService())
                {
                    bool success = await adminService.ProcessUnfreezeRequestAsync(requestId, approve);

                    if (success)
                    {
                        string message = approve ? "Заявка одобрена, пользователь разморожен" : "Заявка отклонена";
                        MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadTabContent();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обработать заявку",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке заявки на разморозку аккаунта {requestId}", ex);
                MessageBox.Show("Произошла ошибка при обработке заявки",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void ApproveAuthorRequestButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                await ProcessAuthorRequest(requestId, true);
            }
        }

        private async void RejectAuthorRequestButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int requestId)
            {
                await ProcessAuthorRequest(requestId, false);
            }
        }

        private async System.Threading.Tasks.Task ProcessAuthorRequest(int requestId, bool approve)
        {
            try
            {
                using (var adminService = new AdminService())
                {
                    bool success = await adminService.ProcessAuthorRequestAsync(requestId, approve);

                    if (success)
                    {
                        string message = approve ? "Заявка одобрена, роль назначена" : "Заявка отклонена";
                        MessageBox.Show(message, "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        await LoadTabContent();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось обработать заявку",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при обработке заявки на роль автора {requestId}", ex);
                MessageBox.Show("Произошла ошибка при обработке заявки",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void UnfreezeBookButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int bookId)
            {
                try
                {
                    using (var bookService = new BookService())
                    {
                        bool success = await bookService.SetBookFrozenStatusAsync(bookId, false);

                        if (success)
                        {
                            MessageBox.Show("Книга разморожена",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            await LoadTabContent();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось разморозить книгу",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError($"Ошибка при разморозке книги {bookId}", ex);
                    MessageBox.Show("Произошла ошибка при разморозке книги",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void UnfreezeUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                try
                {
                    using (var adminService = new AdminService())
                    {
                        bool success = await adminService.SetUserFrozenStatusAsync(userId, false);

                        if (success)
                        {
                            MessageBox.Show("Пользователь разморожен",
                                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            await LoadTabContent();
                        }
                        else
                        {
                            MessageBox.Show("Не удалось разморозить пользователя",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
                    AppLogger.LogError($"Ошибка при разморозке пользователя {userId}", ex);
                    MessageBox.Show("Произошла ошибка при разморозке пользователя",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ChangeRoleButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                if (userId == SessionManager.GetUserId())
                {
                    MessageBox.Show("Вы не можете изменить роль собственного аккаунта.",
                        "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var changeRoleWindow = new ChangeRoleWindow(userId);
                if (changeRoleWindow.ShowDialog() == true)
                {
                    _ = LoadTabContent();
                }
            }
        }

        private void ChangePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                var changePasswordWindow = new ChangePasswordWindow(userId);
                if (changePasswordWindow.ShowDialog() == true)
                {
                    MessageBox.Show("Пароль успешно изменён",
                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        private async void ToggleFreezeUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is int userId)
            {
                if (userId == SessionManager.GetUserId())
                {
                    MessageBox.Show("Вы не можете изменить статус заморозки собственного аккаунта.",
                        "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var user = AllUsersItemsControl.ItemsSource.Cast<dynamic>()
                    .FirstOrDefault(u => u.UserId == userId);

                if (user != null)
                {
                    bool newFrozenStatus = !user.IsFrozen;
                    string action = newFrozenStatus ? "заморозить" : "разморозить";

                    var result = MessageBox.Show($"Вы действительно хотите {action} этого пользователя?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            using (var adminService = new AdminService())
                            {
                                bool success = await adminService.SetUserFrozenStatusAsync(userId, newFrozenStatus);

                                if (success)
                                {
                                    MessageBox.Show($"Пользователь {(newFrozenStatus ? "заморожен" : "разморожен")}",
                                        "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                                    await LoadTabContent();
                                }
                                else
                                {
                                    MessageBox.Show("Не удалось изменить статус пользователя",
                                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            AppLogger.LogError($"Ошибка при изменении статуса заморозки пользователя {userId}", ex);
                            MessageBox.Show("Произошла ошибка",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        }
                    }
                }
            }
        }
    }
}