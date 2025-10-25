using System;
using LibraryManagementSystem.AbstractClasses;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// فئة الكتاب العادي - ترث من الفئة المجردة LibraryItem
    /// تطبيق لمبدأ الوراثة من خلال التوريث من الفئة المجردة
    /// </summary>
    public class Book : LibraryItem
    {
        // خصائص إضافية خاصة بالكتاب العادي
        public string ISBN { get; set; }
        public int PageCount { get; set; }
        public string Genre { get; set; }

        /// <summary>
        /// منشئ الفئة - يستخدم المنشئ الأساسي مع إضافة خصائص جديدة
        /// </summary>
        public Book(string itemId, string title, string author, int publicationYear,
                   string isbn, int pageCount, string genre)
            : base(itemId, title, author, publicationYear)
        {
            ISBN = isbn;
            PageCount = pageCount;
            Genre = genre;
        }

        // ========== إعادة تعريف الدالة المجردة ==========
        /// <summary>
        /// إعادة تعريف الدالة المجردة GetItemDetails
        /// تطبيق لمبدأ تعدد الأشكال من خلال التنفيذ الخاص بالكتاب
        /// </summary>
        public override string GetItemDetails()
        {
            return $"📖 كتاب: {Title} - {Author} ({PublicationYear}) | الرقم الدولي: {ISBN} | الصفحات: {PageCount} | التصنيف: {Genre} | الحالة: {(IsAvailable ? "متاح" : "مستعار")}";
        }

        // ========== تنفيذ الدالة المجردة GetBorrowingPeriod ==========
        /// <summary>
        /// تنفيذ الدالة المجردة لتحديد مدة استعارة الكتاب العادي
        /// </summary>
        protected override int GetBorrowingPeriod()
        {
            return 21; // 3 أسابيع للكتاب العادي
        }

        // ========== إعادة تعريف دالة BorrowItem لإضافة سلوك إضافي ==========
        /// <summary>
        /// إعادة تعريف دالة الاستعارة لإضافة سلوك إضافي خاص بالكتاب
        /// تطبيق لمبدأ تعدد الأشكال من خلال إعادة التعريف
        /// </summary>
        public override void BorrowItem(string borrowerId)
        {
            base.BorrowItem(borrowerId); // استدعاء التنفيذ الأساسي
            Console.WriteLine($"📍 يرجى التعامل مع الكتاب بعناية. التصنيف: {Genre}");
        }
    }
}