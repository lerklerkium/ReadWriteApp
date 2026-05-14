using System;
using System.Collections.Generic;
using System.Windows;
using ReadWriteApp.Services;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Views
{
    public partial class ComplaintWindow : Window
    {
        public enum ComplaintTarget
        {
            Book,
            Review
        }

        private ComplaintTarget target;
        private int targetId;

        public ComplaintWindow(ComplaintTarget target, int targetId)
        {
            InitializeComponent();
            this.target = target;
            this.targetId = targetId;
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var complaintService = new ComplaintService())
                {
                    var complaintTypes = await complaintService.GetComplaintTypesAsync();
                    ComplaintTypeComboBox.ItemsSource = complaintTypes;

                    if (complaintTypes.Count > 0)
                        ComplaintTypeComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при загрузке типов жалоб", ex);
                MessageBox.Show("Ошибка при загрузке данных",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void SubmitButton_Click(object sender, RoutedEventArgs e)
        {
            if (ComplaintTypeComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите тип жалобы",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string complaintText = ComplaintTextBox.Text.Trim();
            int complaintTypeId = (int)ComplaintTypeComboBox.SelectedValue;

            List<string> errors = new List<string>();

            try
            {
                using (var complaintService = new ComplaintService())
                {
                    bool success = false;

                    if (target == ComplaintTarget.Book)
                    {
                        var complaint = await complaintService.CreateBookComplaintAsync(
                            SessionManager.GetUserId(),
                            targetId,
                            complaintTypeId,
                            complaintText,
                            errors);
                        success = complaint != null;
                    }
                    else if (target == ComplaintTarget.Review)
                    {
                        var complaint = await complaintService.CreateReviewComplaintAsync(
                            SessionManager.GetUserId(),
                            targetId,
                            complaintTypeId,
                            complaintText,
                            errors);
                        success = complaint != null;
                    }

                    if (success)
                    {
                        MessageBox.Show(SuccessMessages.ComplaintSent,
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
                AppLogger.LogError("Ошибка при отправке жалобы", ex);
                MessageBox.Show("Произошла ошибка при отправке жалобы",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
