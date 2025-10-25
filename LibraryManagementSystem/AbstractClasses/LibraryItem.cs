using System;
using LibraryManagementSystem.Interfaces;

namespace LibraryManagementSystem.AbstractClasses
{
    /// <summary>
    /// فئة مجردة تمثل العنصر الأساسي في المكتبة
    /// تطبق واجهة IBorrowable وتوفر خصائص ومتطلبات مشتركة
    /// تطبيق كامل لمبدأ التجريد من خلال الفئة المجردة
    /// </summary>
    public abstract class LibraryItem : IBorrowable
    {
        // ========== الخصائص المشتركة مع التغليف الكامل ==========

        /// <summary>
        /// خاصية للقراءة فقط - لا يمكن تعديلها بعد الإنشاء
        /// تطبيق لمبدأ التغليف وحماية البيانات
        /// </summary>
        public string ItemId { get; private set; }

        /// <summary>
        /// خاصية مع تحكم كامل في الوصول والتحقق من الصحة
        /// تطبيق متقدم لمبدأ التغليف
        /// </summary>
        private string _title;
        public string Title
        {
            get { return _title; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _title = value;
                else
                    throw new ArgumentException("لا يمكن أن يكون العنوان فارغاً");
            }
        }

        public string Author { get; set; }
        public int PublicationYear { get; set; }

        // ========== الحقول الخاصة للتغليف الكامل ==========
        private bool _isBorrowed;
        private string _currentBorrowerId;
        private DateTime _dueDate;

        // ========== المنشئ (Constructor) ==========
        protected LibraryItem(string itemId, string title, string author, int publicationYear)
        {
            // التحقق من صحة البيانات عند الإنشاء
            if (string.IsNullOrWhiteSpace(itemId))
                throw new ArgumentException("معرف العنصر غير صالح");

            ItemId = itemId;
            Title = title;
            Author = author;
            PublicationYear = publicationYear;
            _isBorrowed = false; // الحالة الافتراضية
        }

        // ========== الدالة المجردة (يجب على الفئات الفرعية تنفيذها) ==========
        /// <summary>
        /// دالة مجردة يجب على كل فئة فرعية تنفيذها بطريقتها الخاصة
        /// تطبيق لمبدأ التجريد من خلال الدوال المجردة
        /// </summary>
        public abstract string GetItemDetails();

        // ========== التطبيق الأساسي للواجهة (يمكن للفئات الفرعية Override) ==========
        public virtual void BorrowItem(string borrowerId)
        {
            if (!_isBorrowed && !string.IsNullOrWhiteSpace(borrowerId))
            {
                _isBorrowed = true;
                _currentBorrowerId = borrowerId;
                _dueDate = DateTime.Now.AddDays(GetBorrowingPeriod());
                Console.WriteLine($"{Title} تم استعارته بواسطة {borrowerId}. موعد الإرجاع: {_dueDate:yyyy-MM-dd}");
            }
            else
            {
                throw new InvalidOperationException("العنصر غير متاح للاستعارة أو رقم العضوية غير صالح");
            }
        }

        public virtual void ReturnItem()
        {
            if (_isBorrowed)
            {
                _isBorrowed = false;
                Console.WriteLine($"{Title} تم إرجاعه بواسطة {_currentBorrowerId}");
                _currentBorrowerId = null;
            }
        }

        public virtual bool IsAvailable => !_isBorrowed;
        public virtual DateTime DueDate => _dueDate;

        // ========== دالة مجردة لتحديد مدة الاستعارة (تختلف حسب نوع العنصر) ==========
        /// <summary>
        /// دالة مجردة لتحديد مدة الاستعارة - كل فئة فرعية تنفذها differently
        /// تطبيق لمبدأ تعدد الأشكال من خلال التنفيذ المختلف
        /// </summary>
        protected abstract int GetBorrowingPeriod();
    }
}