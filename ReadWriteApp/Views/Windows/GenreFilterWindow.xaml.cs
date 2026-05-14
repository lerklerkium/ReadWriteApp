using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using ReadWriteApp.Services;
using ReadWriteApp.Models;

namespace ReadWriteApp.Views
{
    public class GenreViewModel
    {
        public int GenreId { get; set; }
        public string GenreName { get; set; }
        public bool IsSelected { get; set; }
    }

    public partial class GenreFilterWindow : Window
    {
        public List<int> SelectedGenreIds { get; private set; }
        private List<GenreViewModel> genreViewModels;

        public GenreFilterWindow(List<int> currentlySelectedIds)
        {
            InitializeComponent();
            SelectedGenreIds = new List<int>(currentlySelectedIds ?? new List<int>());
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var genreService = new GenreService())
                {
                    var genres = await genreService.GetAllGenresAsync();

                    genreViewModels = genres.Select(g => new GenreViewModel
                    {
                        GenreId = g.GenreId,
                        GenreName = g.GenreName,
                        IsSelected = SelectedGenreIds.Contains(g.GenreId)
                    }).ToList();

                    GenresItemsControl.ItemsSource = genreViewModels;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке жанров: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedGenreIds = genreViewModels
                .Where(g => g.IsSelected)
                .Select(g => g.GenreId)
                .ToList();

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
