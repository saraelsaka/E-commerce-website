namespace Voltix.Web.Helpers
{
    /// <summary>
    /// Picks the wording that matches the language the visitor chose. The controllers
    /// store the message already translated, so a toast or an alert is never half
    /// Arabic and half English: the page language decides, once, at the source.
    /// </summary>
    public static class Messages
    {
        public static string Pick(HttpRequest request, string arabic, string english)
        {
            if (Language.IsArabic(request))
            {
                return arabic;
            }

            return english;
        }
    }
}
