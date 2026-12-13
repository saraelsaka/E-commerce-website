using Microsoft.AspNetCore.Http;

namespace Voltix.Web.Helpers
{
    // The page language is chosen in the browser, so it is kept in a small cookie
    // and the server uses it for the messages it sends back.
    public static class Language
    {
        public static bool IsArabic(HttpRequest request)
        {
            return request.Cookies["vx-lang"] == "ar";
        }

        public static string Pick(HttpRequest request, string arabic, string english)
        {
            if (IsArabic(request))
            {
                return arabic;
            }

            return english;
        }
    }
}
