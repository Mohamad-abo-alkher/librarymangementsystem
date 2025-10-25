using System;
using LibraryManagementSystem.AbstractClasses;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// فئة الكتاب المرجعي - ترث من الفئة المجردة LibraryItem
    /// تطبيق لمبدأ الوراثة مع سلوك مختلف
    /// </summary>
    public class ReferenceBook : LibraryItem
    {
        // خصائص إضافية خاصة بالكتاب المرجعي
        public string Field { get; set; }
        public bool IsRestricted { get; set; }

        public ReferenceBook(string itemId, string title, string author, int publicationYear,
                            string field, bool isRestricted = false)
            : base(itemId, title, author, publicationYear)
        {
            Field = field;
            IsRestricted = isRestricted;
        }

        // ========== إعادة تعريف الدالة المجردة ==========
        /// <summary>
        /// إعادة تعريف الدالة المجردة بطريقة تختلف عن الفئات الأخرى
        /// تطبيق لمبدأ تعدد الأشكال
        /// </summary>
        public override string GetItemDetails()
        {
            string restriction = IsRestricted ? "مقيد - للاستخدام الداخلي فقط" : "للجمهور";
            return $"📚 مرجع: {Title} - {Author} | المجال: {Field} | {restriction}";
        }

        // ========== تنفيذ الدالة المجردة GetBorrowingPeriod ==========
        protected override int GetBorrowingPeriod()
        {
            return 0; // لا يمكن استعارة الكتاب المرجعي
        }

        // ========== إعادة تعريف كاملة لـ BorrowItem لمنع الاستعارة ==========
        /// <summary>
        /// إعادة تعريف كاملة لمنع استعارة الكتاب المرجعي
        /// تطبيق متقدم لمبدأ تعدد الأشكال من خلال سلوك مختلف كلياً
        /// </summary>
        public override void BorrowItem(string borrowerId)
        {
            if (IsRestricted)
            {
                throw new InvalidOperationException($"الكتاب المرجعي المقيد '{Title}' لا يمكن استعارته. للاستخدام داخل المكتبة فقط.");
            }
            else
            {
                throw new InvalidOperationException($"الكتاب المرجعي '{Title}' لا يمكن استعارته. يرجى استخدامه داخل المكتبة.");
            }
        }

        // ========== إعادة تعريف خاصية IsAvailable ==========
        /// <summary>
        /// إعادة تعريف الخاصية لتكون دائماً false للكتاب المرجعي
        /// </summary>
        public override bool IsAvailable => false; // دائمًا غير متاح للاستعارة
    }
}