using System;
using System.Threading;
using LibraryManagementSystem.AbstractClasses;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Utilities;

namespace LibraryManagementSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // ========== إعدادات أولية ==========
            Console.Title = "نظام إدارة المكتبة - تطبيق مبادئ OOP";
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("=== نظام إدارة المكتبة ===");
            Console.WriteLine("تطبيق كامل لمبادئ البرمجة كائنية التوجه\n");

            // ========== إنشاء كائنات الخدمات ==========
            var libraryService = new LibraryService();
            var notificationService = new NotificationService();

            // ========== الاشتراك في الأحداث ==========
            libraryService.OnOperationPerformed += (message) =>
            {
                Console.WriteLine($"[حدث المكتبة] {message}");
            };

            notificationService.SubscribeToAllNotifications((message, type) =>
            {
                var originalColor = Console.ForegroundColor;
                switch (type)
                {
                    case "نجاح":
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case "تحذير":
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case "خطأ":
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }
                Console.WriteLine($"[{type}] {message}");
                Console.ForegroundColor = originalColor;
            });

            // ========== استخدام الفئة الساكنة مباشرة ==========
            Validator.DisplayApplicationInfo();
            Console.WriteLine();

            // ========== إنشاء عناصر متنوعة من الفئات الفرعية ==========
            Console.WriteLine("--- إنشاء عناصر المكتبة ---");

            var book1 = new Book("BK001", "الأيام", "طه حسين", 1929, "978-977021", 280, "سيرة ذاتية");
            var book2 = new Book("BK002", "قصة مدينتين", "تشارلز ديكنز", 1859, "978-014043", 448, "رواية تاريخية");

            var referenceBook = new ReferenceBook("REF001", "الموسوعة العربية العالمية", "مؤسسة أعمال الموسوعة", 1996, "موسوعة", false);
            var restrictedReference = new ReferenceBook("REF002", "أبحاث سرية في الفيزياء", "معهد الأبحاث المتقدمة", 2023, "فيزياء", true);

            var audioBook = new AudioBook("AUD001", "القرآن الكريم", "الله", 0, "مشاري العفاسي", new TimeSpan(6, 0, 0), "MP3");

            // ========== إضافة العناصر إلى المكتبة ==========
            Console.WriteLine("\n--- إضافة العناصر إلى المكتبة ---");
            libraryService.AddItem(book1);
            libraryService.AddItem(book2);
            libraryService.AddItem(referenceBook);
            libraryService.AddItem(restrictedReference);
            libraryService.AddItem(audioBook);

            notificationService.NotifySuccess("تمت إضافة جميع العناصر بنجاح");

            // ========== إظهار تعدد الأشكال ==========
            Console.WriteLine("\n--- عرض جميع العناصر (تعدد الأشكال) ---");
            libraryService.DisplayAllItems();

            // ========== اختبار عمليات الاستعارة (تعدد الأشكال) ==========
            Console.WriteLine("\n--- اختبار عمليات الاستعارة ---");

            // استعارة ناجحة
            Console.WriteLine("\n١. محاولة استعارة كتاب عادي:");
            libraryService.BorrowItemById("BK001", "عضو_١٢٣");

            // محاولة استعارة كتاب already borrowed
            Console.WriteLine("\n٢. محاولة استعارة كتاب مستعار بالفعل:");
            libraryService.BorrowItemById("BK001", "عضو_٤٥٦");

            // محاولة استعارة كتاب مرجعي
            Console.WriteLine("\n٣. محاولة استعارة كتاب مرجعي:");
            try
            {
                libraryService.BorrowItemById("REF001", "عضو_١٢٣");
            }
            catch (Exception ex)
            {
                notificationService.NotifyError($"محاولة استعارة كتاب مرجعي: {ex.Message}");
            }

            // محاولة استعارة كتاب مسموع
            Console.WriteLine("\n٤. محاولة استعارة كتاب مسموع:");
            libraryService.BorrowItemById("AUD001", "عضو_٧٨٩");

            // ========== البحث (تعدد الأشكال) ==========
            Console.WriteLine("\n--- اختبار functionality البحث ---");
            libraryService.SearchItems("العربية");

            // ========== إرجاع عنصر ==========
            Console.WriteLine("\n--- اختبار إرجاع العنصر ---");
            var borrowedBook = libraryService.GetItemById("BK001");
            if (borrowedBook != null)
            {
                borrowedBook.ReturnItem();
                notificationService.NotifySuccess("تم إرجاع العنصر بنجاح");
            }

            // ========== إظهار الإحصاءات ==========
            Console.WriteLine("\n--- إحصاءات المكتبة ---");
            libraryService.DisplayStatistics();

            // ========== استخدام الفئة الساكنة مباشرة ==========
            Console.WriteLine("\n--- اختبار الفئة الساكنة Validator ---");
            TestStaticValidator();

            // ========== إظهار الخاصية الساكنة ==========
            Console.WriteLine($"\nإجمالي العناصر المعالجة (خاصية ساكنة): {LibraryService.TotalItemsProcessed}");

            // ========== نهاية البرنامج ==========
            Console.WriteLine("\n=== انتهى البرنامج بنجاح ===");
            Console.WriteLine("تم تطبيق جميع مبادئ OOP بنجاح:");
            Console.WriteLine("✅ التجريد (واجهة + فئة مجردة)");
            Console.WriteLine("✅ الوراثة (3 فئات فرعية)");
            Console.WriteLine("✅ تعدد الأشكال (إعادة تعريف + قائمة متعددة)");
            Console.WriteLine("✅ التغليف (حقول خاصة + خصائص)");
            Console.WriteLine("✅ التفويض والأحداث");
            Console.WriteLine("✅ الأعضاء الساكنة");

            Console.WriteLine("\nاضغط أي مخرج للخروج...");
            Console.ReadKey();
        }

        /// <summary>
        /// دالة لاختبار الفئة الساكنة Validator
        /// </summary>
        static void TestStaticValidator()
        {
            Console.WriteLine("اختبار الفئة الساكنة Validator:");
            Console.WriteLine($"هل 'مرحبا' نص صالح؟ {Validator.IsStringValid("مرحبا")}");
            Console.WriteLine($"هل 'أ' نص صالح؟ {Validator.IsStringValid("أ")}");
            Console.WriteLine($"هل 'test@email.com' بريد صالح؟ {Validator.IsEmailValid("test@email.com")}");
            Console.WriteLine($"هل '١٢٣' معرف صالح؟ {Validator.IsIdValid("١٢٣")}");
            Console.WriteLine($"هل ٢٠٢٥ سنة صالحة؟ {Validator.IsYearValid(2025)}");
        }
    }
}