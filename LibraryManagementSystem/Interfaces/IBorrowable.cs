using System;

namespace LibraryManagementSystem.Interfaces
{
    /// <summary>
    /// واجهة تحدد العمليات الأساسية لأي عنصر يمكن استعارته في المكتبة
    /// هذا تطبيق لمبدأ التجريد من خلال تعريف العمليات بدون تنفيذ
    /// </summary>
    public interface IBorrowable
    {
        /// <summary>
        /// عملية استعارة العنصر - تطبيق للعملية المجردة
        /// </summary>
        /// <param name="borrowerId">رقم العضوية للمستعير</param>
        void BorrowItem(string borrowerId);

        /// <summary>
        /// عملية إرجاع العنصر - تطبيق للعملية المجردة
        /// </summary>
        void ReturnItem();

        /// <summary>
        /// خاصية تحدد إذا كان العنصر متاح للاستعارة
        /// تطبيق للخاصية المجردة في الواجهة
        /// </summary>
        bool IsAvailable { get; }

        /// <summary>
        /// خاصية تحدد موعد الإرجاع المتوقع
        /// </summary>
        DateTime DueDate { get; }
    }
}