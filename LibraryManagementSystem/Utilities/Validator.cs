using System;
using System.Text.RegularExpressions;

namespace LibraryManagementSystem.Utilities
{
    /// <summary>
    /// فئة ساكنة تحتوي على دوال للتحقق من صحة البيانات
    /// لا يمكن إنشاء كائنات منها، وتستخدم مباشرة
    /// تطبيق كامل لمبدأ الأعضاء الساكنة
    /// </summary>
    public static class Validator
    {
        // ========== دوال ساكنة للتحقق من النصوص ==========

        /// <summary>
        /// التحقق من صحة النص - دالة ساكنة
        /// </summary>
        public static bool IsStringValid(string text)
        {
            return !string.IsNullOrWhiteSpace(text) && text.Trim().Length >= 2;
        }

        /// <summary>
        /// التحقق من صحة المعرف - دالة ساكنة
        /// </summary>
        public static bool IsIdValid(string id)
        {
            return !string.IsNullOrWhiteSpace(id) && id.Length >= 3 && id.Length <= 20;
        }

        /// <summary>
        /// التحقق من صحة السنة - دالة ساكنة
        /// </summary>
        public static bool IsYearValid(int year)
        {
            return year >= 1000 && year <= DateTime.Now.Year + 1;
        }

        /// <summary>
        /// التحقق من صحة البريد الإلكتروني - دالة ساكنة
        /// </summary>
        public static bool IsEmailValid(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// التحقق من صحة رقم الهاتف - دالة ساكنة
        /// </summary>
        public static bool IsPhoneNumberValid(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            var cleaned = Regex.Replace(phoneNumber, @"[\s\-\(\)]", "");
            return cleaned.Length >= 10 && long.TryParse(cleaned, out _);
        }

        /// <summary>
        /// التحقق من صحة الرقم الدولي للكتاب - دالة ساكنة
        /// </summary>
        public static bool IsISBNValid(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return false;

            var cleanIsbn = isbn.Replace("-", "").Replace(" ", "");
            return cleanIsbn.Length == 10 || cleanIsbn.Length == 13;
        }

        // ========== خاصية ساكنة للإعدادات ==========
        /// <summary>
        /// خاصية ساكنة للإعدادات العامة
        /// </summary>
        public static string ApplicationName { get; } = "نظام إدارة المكتبة";

        // ========== دالة ساكنة لعرض معلومات التطبيق ==========
        /// <summary>
        /// دالة ساكنة لعرض معلومات عن التطبيق
        /// </summary>
        public static void DisplayApplicationInfo()
        {
            Console.WriteLine($"=== {ApplicationName} ===");
            Console.WriteLine($"الإصدار: 1.0 | التاريخ: {DateTime.Now:yyyy-MM-dd}");
        }
    }
}