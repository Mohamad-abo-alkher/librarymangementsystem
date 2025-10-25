using System;
using LibraryManagementSystem.AbstractClasses;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// فئة الكتاب المسموع - ترث من الفئة المجردة LibraryItem
    /// تطبيق لمبدأ الوراثة مع خصائص وسلوك مختلف
    /// </summary>
    public class AudioBook : LibraryItem
    {
        // خصائص إضافية خاصة بالكتاب المسموع
        public string Narrator { get; set; }
        public TimeSpan Duration { get; set; }
        public string Format { get; set; }

        public AudioBook(string itemId, string title, string author, int publicationYear,
                        string narrator, TimeSpan duration, string format = "MP3")
            : base(itemId, title, author, publicationYear)
        {
            Narrator = narrator;
            Duration = duration;
            Format = format;
        }

        // ========== إعادة تعريف الدالة المجردة ==========
        /// <summary>
        /// إعادة تعريف الدالة المجردة بطريقة تناسب الكتاب المسموع
        /// تطبيق لمبدأ تعدد الأشكال
        /// </summary>
        public override string GetItemDetails()
        {
            return $"🎧 كتاب مسموع: {Title} - {Author} | القارئ: {Narrator} | المدة: {Duration:hh\\:mm} | الصيغة: {Format} | الحالة: {(IsAvailable ? "متاح" : "مستعار")}";
        }

        // ========== تنفيذ الدالة المجردة GetBorrowingPeriod ==========
        protected override int GetBorrowingPeriod()
        {
            return 14; // أسبوعين للكتاب المسموع
        }

        // ========== إعادة تعريف دالة BorrowItem مع سلوك مختلف ==========
        /// <summary>
        /// إعادة تعريف دالة الاستعارة مع إضافة سلوك خاص بالكتاب المسموع
        /// تطبيق لمبدأ تعدد الأشكال
        /// </summary>
        public override void BorrowItem(string borrowerId)
        {
            base.BorrowItem(borrowerId);
            Console.WriteLine($"📥 صيغة الملف: {Format}. تم إرسال تعليمات التحميل إلى العضو {borrowerId}");
        }
    }
}