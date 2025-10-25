using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementSystem.AbstractClasses;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.Services
{
    /// <summary>
    /// فئة الخدمة الرئيسية لإدارة المكتبة وإظهار تعدد الأشكال
    /// تطبيق متكامل لمبدأ تعدد الأشكال من خلال التعامل مع الكائنات المختلفة كنوع أساسي واحد
    /// </summary>
    public class LibraryService
    {
        // ========== القائمة التي تظهر تعدد الأشكال ==========
        /// <summary>
        /// قائمة من الكائنات المشتقة من الفئة المجردة LibraryItem
        /// تطبيق عملي لمبدأ تعدد الأشكال من خلال تخزين أنواع مختلفة في قائمة واحدة
        /// </summary>
        private List<LibraryItem> _libraryItems = new List<LibraryItem>();

        // ========== الخاصية الساكنة (سيتم شرحها لاحقاً) ==========
        /// <summary>
        /// خاصية ساكنة لحساب إجمالي العناصر المعالجة
        /// تطبيق لمبدأ الأعضاء الساكنة
        /// </summary>
        public static int TotalItemsProcessed { get; private set; }

        // ========== التفويضات والأحداث (سيتم شرحها لاحقاً) ==========
        /// <summary>
        /// تعريف تفويض (Delegate) للتعامل مع عمليات المكتبة
        /// تطبيق لمبدأ التفويض
        /// </summary>
        public delegate void LibraryOperationHandler(string message);

        /// <summary>
        /// حدث لإشعار عند تنفيذ أي عملية في المكتبة
        /// تطبيق لمبدأ الأحداث
        /// </summary>
        public event LibraryOperationHandler OnOperationPerformed;

        // ========== طريقة إضافة عناصر إلى المكتبة ==========
        /// <summary>
        /// إضافة عنصر جديد إلى المكتبة
        /// </summary>
        public void AddItem(LibraryItem item)
        {
            if (item != null && !string.IsNullOrWhiteSpace(item.Title))
            {
                _libraryItems.Add(item);
                TotalItemsProcessed++; // زيادة العداد الساكن
                OnOperationPerformed?.Invoke($"تمت إضافة عنصر: {item.Title}");
            }
        }

        // ========== طريقة لعرض جميع العناصر (تعدد الأشكال) ==========
        /// <summary>
        /// عرض جميع العناصر في المكتبة - تعدد الأشكال في أبهى صورة
        /// هنا نتعامل مع جميع العناصر كنوعها الأساسي LibraryItem
        /// ولكن كل عنصر ينفذ الدالة بطريقته الخاصة
        /// </summary>
        public void DisplayAllItems()
        {
            Console.WriteLine("=== جميع عناصر المكتبة ===");

            foreach (var item in _libraryItems)
            {
                // تعدد الأشكال: نفس الاستدعاء GetItemDetails() ولكن تنفيذ مختلف لكل نوع
                Console.WriteLine(item.GetItemDetails());
            }

            OnOperationPerformed?.Invoke($"تم عرض جميع العناصر ({_libraryItems.Count} عنصر)");
        }

        // ========== عملية استعارة عنصر (تعدد الأشكال) ==========
        /// <summary>
        /// استعارة عنصر محدد - تعدد الأشكال في العمل
        /// نفس الاستدعاء BorrowItem() ولكن سلوك مختلف حسب نوع العنصر
        /// </summary>
        public void BorrowItemById(string itemId, string borrowerId)
        {
            var item = _libraryItems.FirstOrDefault(i => i.ItemId == itemId);
            if (item != null)
            {
                try
                {
                    // تعدد الأشكال: نفس الاستدعاء ولكن سلوك مختلف حسب النوع
                    item.BorrowItem(borrowerId);
                    OnOperationPerformed?.Invoke($"تم استعارة العنصر {itemId} بواسطة {borrowerId}");
                }
                catch (InvalidOperationException ex)
                {
                    OnOperationPerformed?.Invoke($"فشلت عملية الاستعارة: {ex.Message}");
                    Console.WriteLine($"❌ خطأ: {ex.Message}");
                }
            }
            else
            {
                OnOperationPerformed?.Invoke($"العنصر {itemId} غير موجود");
                Console.WriteLine($"العنصر {itemId} غير موجود.");
            }
        }

        // ========== البحث في العناصر (تعدد الأشكال) ==========
        /// <summary>
        /// البحث في عناصر المكتبة - تطبيق إضافي لتعدد الأشكال
        /// </summary>
        public void SearchItems(string searchTerm)
        {
            var results = _libraryItems.Where(item =>
                item.Title.Contains(searchTerm) ||
                item.Author.Contains(searchTerm)).ToList();

            Console.WriteLine($"=== نتائج البحث عن '{searchTerm}' ===");
            foreach (var item in results)
            {
                // تعدد الأشكال: كل عنصر يعرض تفاصيله بطريقته
                Console.WriteLine(item.GetItemDetails());
            }

            OnOperationPerformed?.Invoke($"تم البحث عن '{searchTerm}'. العثور على {results.Count} عنصر.");
        }

        // ========== عرض إحصاءات المكتبة ==========
        /// <summary>
        /// عرض إحصاءات المكتبة مع استخدام الخاصية الساكنة
        /// </summary>
        public void DisplayStatistics()
        {
            var availableItems = _libraryItems.Count(item => item.IsAvailable);
            var borrowedItems = _libraryItems.Count(item => !item.IsAvailable);

            Console.WriteLine("=== إحصاءات المكتبة ===");
            Console.WriteLine($"إجمالي العناصر: {_libraryItems.Count}");
            Console.WriteLine($"العناصر المتاحة: {availableItems}");
            Console.WriteLine($"العناصر المستعارة: {borrowedItems}");
            Console.WriteLine($"إجمالي العناصر المعالجة: {TotalItemsProcessed}");
        }

        // ========== طريقة للحصول على عنصر محدد ==========
        public LibraryItem GetItemById(string itemId)
        {
            return _libraryItems.FirstOrDefault(item => item.ItemId == itemId);
        }

        // ========== طريقة للحصول على جميع العناصر ==========
        public List<LibraryItem> GetAllItems()
        {
            return new List<LibraryItem>(_libraryItems);
        }
    }
}