using ReadWriteApp.Models;

namespace ReadWriteApp.Helpers
{
    public static class SessionManager
    {
        public static User CurrentUser { get; set; }

        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout()
        {
            AppLogger.LogInfo($"Пользователь {CurrentUser?.Login} вышел из системы");
            CurrentUser = null;
        }

        public static bool IsAdmin()
        {
            if (CurrentUser == null || CurrentUser.Role == null)
                return false;

            return CurrentUser.Role.RoleName == RoleNames.Administrator;
        }

        public static bool IsAuthor()
        {
            if (CurrentUser == null || CurrentUser.Role == null)
                return false;

            return CurrentUser.Role.RoleName == RoleNames.Author;
        }

        public static bool IsFrozen()
        {
            if (CurrentUser == null)
                return false;

            return CurrentUser.IsFrozen;
        }

        public static string GetRoleName()
        {
            return CurrentUser?.Role?.RoleName ?? "Неизвестно";
        }

        public static int GetUserId()
        {
            return CurrentUser?.UserId ?? 0;
        }
    }
}
