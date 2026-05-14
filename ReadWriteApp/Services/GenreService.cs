using System;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ReadWriteApp.Models;
using ReadWriteApp.DTOs;
using ReadWriteApp.Helpers;

namespace ReadWriteApp.Services
{
    public class GenreService : IDisposable
    {
        private readonly ReadWriteDbContext _context;
        private bool _disposed = false;

        public GenreService(ReadWriteDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public GenreService() : this(new ReadWriteDbContext())
        {
        }

        public async Task<List<Genre>> GetAllGenresAsync()
        {
            try
            {
                return await _context.Genres.OrderBy(g => g.GenreName).ToListAsync();
            }
            catch (Exception ex)
            {
                AppLogger.LogError("Ошибка при получении списка жанров", ex);
                return new List<Genre>();
            }
        }

        public async Task<Genre> GetGenreByIdAsync(int genreId)
        {
            try
            {
                return await _context.Genres.FindAsync(genreId);
            }
            catch (Exception ex)
            {
                AppLogger.LogError($"Ошибка при получении жанра с ID {genreId}", ex);
                return null;
            }
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context?.Dispose();
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
