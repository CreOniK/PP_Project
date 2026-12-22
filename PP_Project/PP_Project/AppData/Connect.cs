using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace PP_Project.AppData
{
    internal class Connect
    {
        // Основной контекст для чтения (можно оставить, но для операций записи лучше новый)
        public static BoilerAssemblyDBEntities c;

        public static Employees CurrentUser { get; set; }
        public static BoilerAssemblyDBEntities context
        {
            get
            {
                if (c == null)
                    c = new BoilerAssemblyDBEntities();
                return c;
            }
        }

        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        // Проверка существования логина (новый контекст)
        public static bool IsUserExists(string login)
        {
            using (var db = new BoilerAssemblyDBEntities())
            {
                return db.Employees.Any(u => u.Logins == login);
            }
        }

        // Аутентификация (новый контекст)
        public static Employees Authenticate(string login, string password)
        {
            string hashedPassword = HashPassword(password);
            using (var db = new BoilerAssemblyDBEntities())
            {
                return db.Employees.FirstOrDefault(u => u.Logins == login && u.PasswordHash == hashedPassword);
            }
        }

        // Регистрация (новый контекст)
        public static bool RegisterEmployee(Employees employee, string password)
        {
            try
            {
                using (var db = new BoilerAssemblyDBEntities())
                {
                    // повторная проверка в этой же транзакции
                    if (db.Employees.Any(u => u.Logins == employee.Logins))
                        return false;

                    employee.PasswordHash = HashPassword(password);
                    db.Employees.Add(employee);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка регистрации: {ex.Message}");
                return false;
            }
        }
    }
}