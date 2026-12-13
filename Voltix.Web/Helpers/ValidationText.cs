using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Voltix.Web.Helpers
{
    /// <summary>
    /// The data annotations carry the Arabic wording, because Arabic is the default
    /// language of the shop. When the visitor reads the site in English the same
    /// errors are shown in English, from this small table.
    /// </summary>
    public static class ValidationText
    {
        private static readonly Dictionary<string, string> English = new Dictionary<string, string>
        {
            { "أدخل الاسم الأول", "Enter your first name" },
            { "أدخل اسم العائلة", "Enter your last name" },
            { "أدخل البريد الإلكتروني", "Enter your email" },
            { "البريد الإلكتروني غير صحيح", "That email does not look right" },
            { "أدخل كلمة المرور", "Enter your password" },
            { "يجب ألا تقل كلمة المرور عن 8 أحرف", "The password needs at least 8 characters" },
            { "أعد إدخال كلمة المرور", "Repeat the password" },
            { "أدخل كلمة المرور الحالي", "Enter your current password" },
            { "أدخل كلمة المرور الجديد", "Enter the new password" },
            { "أعد إدخال كلمة المرور الجديد", "Repeat the new password" },
            { "كلمتا المرور غير متطابقتين", "The two passwords do not match" },
            { "أدخل اسم العنوان مثل المنزل أو العمل", "Enter a label such as Home or Work" },
            { "أدخل اسم المستلم", "Enter the recipient name" },
            { "أدخل رقم الهاتف", "Enter the phone number" },
            { "أدخل اسم الشارع", "Enter the street" },
            { "أدخل المدينة", "Enter the city" },
            { "اختر المحافظة", "Choose the governorate" },
            { "اختر طريقة الدفع", "Choose the payment method" },
            { "أدخل اسم القسم", "Enter the category name" },
            { "الترتيب من 0 إلى 100", "The order must be between 0 and 100" },
            { "أدخل اسم المنتج", "Enter the product name" },
            { "اختر القسم", "Choose the category" },
            { "اختر العلامة التجارية", "Choose the brand" },
            { "أدخل سعرًا أكبر من صفر", "Enter a price above zero" },
            { "السعر قبل الخصم أكبر من الحد المسموح", "The price before the discount is above the limit" },
            { "الكمية غير صحيحة", "The quantity is not valid" }
        };

        public static void Translate(ModelStateDictionary modelState, HttpRequest request)
        {
            if (Language.IsArabic(request))
            {
                return;
            }

            foreach (var key in modelState.Keys.ToList())
            {
                var entry = modelState[key];

                if (entry == null)
                {
                    continue;
                }

                bool translated = false;
                var texts = new List<string>();

                foreach (var error in entry.Errors)
                {
                    if (error.ErrorMessage != null && English.ContainsKey(error.ErrorMessage))
                    {
                        texts.Add(English[error.ErrorMessage]);
                        translated = true;
                    }
                    else if (error.ErrorMessage != null)
                    {
                        texts.Add(error.ErrorMessage);
                    }
                }

                if (!translated)
                {
                    continue;
                }

                entry.Errors.Clear();

                foreach (var text in texts)
                {
                    entry.Errors.Add(new ModelError(text));
                }
            }
        }
    }
}
