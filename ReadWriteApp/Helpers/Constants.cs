namespace ReadWriteApp.Helpers
{
    public static class RoleNames
    {
        public const string Reader = "Читатель";
        public const string Author = "Автор";
        public const string Administrator = "Администратор";
    }

    public static class ReadingListStatusNames
    {
        public const string Abandoned = "Заброшено";
        public const string Planned = "В планах";
        public const string Reading = "Читаю";
        public const string Completed = "Прочитано";
    }

    public static class ErrorMessages
    {
        public const string DatabaseError = "Ошибка базы данных: {0}";
        public const string LoginEmpty = "Логин не может быть пустым";
        public const string PasswordEmpty = "Пароль не может быть пустым";
        public const string EmailEmpty = "Email не может быть пустым";
        public const string InvalidCredentials = "Неверный логин или пароль";
        public const string UserAlreadyExists = "Пользователь с таким логином уже существует";
        public const string EmailAlreadyExists = "Пользователь с таким email уже зарегистрирован";
        public const string BookNotFound = "Книга не найдена";
        public const string UserNotFound = "Пользователь не найден";
        public const string ReviewNotFound = "Отзыв не найден";
    }

    public static class SuccessMessages
    {
        public const string LoginSuccess = "Вы успешно авторизованы!";
        public const string RegisterSuccess = "Регистрация прошла успешно!";
        public const string BookCreated = "Книга успешно создана!";
        public const string BookUpdated = "Книга успешно обновлена!";
        public const string ReviewCreated = "Отзыв успешно добавлен!";
        public const string ComplaintSent = "Жалоба успешно отправлена!";
    }

    public static class FilePaths
    {
        public const string DataDirectory = "./data/";
        public const string IconsDirectory = "./data/";
        public const string CoversDirectory = "./data/";
    }
}
