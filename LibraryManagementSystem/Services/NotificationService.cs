using System;

namespace LibraryManagementSystem.Services
{
    /// <summary>
    /// فئة مستقلة لإدارة الإشعارات باستخدام التفويض والأحداث
    /// تطبيق كامل لمبدأ التفويض والأحداث
    /// </summary>
    public class NotificationService
    {
        // ========== تعريف التفويض (Delegate) ==========
        /// <summary>
        /// تفويض لتحديد شكل دالة معالجة الإشعارات
        /// تطبيق لمبدأ التفويض
        /// </summary>
        /// <param name="message">نص الرسالة</param>
        /// <param name="notificationType">نوع الإشعار</param>
        public delegate void NotificationHandler(string message, string notificationType);

        // ========== تعريف الأحداث بناءً على التفويض ==========
        /// <summary>
        /// حدث للإشعارات الناجحة - يتم إطلاقه عند نجاح العملية
        /// </summary>
        public event NotificationHandler OnSuccessNotification;

        /// <summary>
        /// حدث للإشعارات التحذيرية - يتم إطلاقه عند وجود تحذير
        /// </summary>
        public event NotificationHandler OnWarningNotification;

        /// <summary>
        /// حدث للإشعارات الخطأ - يتم إطلاقه عند حدوث خطأ
        /// </summary>
        public event NotificationHandler OnErrorNotification;

        // ========== طرق لإطلاق الأحداث ==========
        /// <summary>
        /// إطلاق حدث الإشعار الناجح
        /// </summary>
        public void NotifySuccess(string message)
        {
            // ?.Invoke للتأكد من وجود مشتركين في الحدث
            OnSuccessNotification?.Invoke(message, "نجاح");
            LogNotification($"نجاح: {message}");
        }

        /// <summary>
        /// إطلاق حدث الإشعار التحذيري
        /// </summary>
        public void NotifyWarning(string message)
        {
            OnWarningNotification?.Invoke(message, "تحذير");
            LogNotification($"تحذير: {message}");
        }

        /// <summary>
        /// إطلاق حدث الإشعار الخطأ
        /// </summary>
        public void NotifyError(string message)
        {
            OnErrorNotification?.Invoke(message, "خطأ");
            LogNotification($"خطأ: {message}");
        }

        // ========== دالة ساكنة لتسجيل الإشعارات ==========
        /// <summary>
        /// دالة ساكنة لتسجيل الإشعارات في السجل
        /// تطبيق للأعضاء الساكنة
        /// </summary>
        private static void LogNotification(string logMessage)
        {
            Console.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {logMessage}");
        }

        // ========== دالة للاشتراك في جميع الأحداث مرة واحدة ==========
        /// <summary>
        /// طريقة مريحة للاشتراك في جميع أنواع الإشعارات مرة واحدة
        /// </summary>
        public void SubscribeToAllNotifications(Action<string, string> notificationCallback)
        {
            OnSuccessNotification += (msg, type) => notificationCallback(msg, type);
            OnWarningNotification += (msg, type) => notificationCallback(msg, type);
            OnErrorNotification += (msg, type) => notificationCallback(msg, type);
        }

        // ========== طرق لإلغاء الاشتراك ==========
        public void UnsubscribeFromAllNotifications()
        {
            OnSuccessNotification = null;
            OnWarningNotification = null;
            OnErrorNotification = null;
        }
    }
}