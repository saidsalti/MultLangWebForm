using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;

namespace MultLang.Helper
{
    public static class CultureManager
    {
        public static readonly Dictionary<string, string> SupportedLanguages = new Dictionary<string, string>
        {
            { "en", "English" },
            { "ar", "اللغة العربية" }
        };
        public static string LANGUAGE_COOKIE_NAME
        {
            get
            {
                var name = "AppLanguage";
                if (ConfigurationManager.AppSettings["LANGUAGE_COOKIE_NAME"] != null)
                {
                    name = ConfigurationManager.AppSettings["LANGUAGE_COOKIE_NAME"]; 
                }
                return name;
            }
        }

        public static string LANGUAGE_SESSION_KEY
        {
            get
            {
                var name = "CurrentLanguage";
                if (ConfigurationManager.AppSettings["LANGUAGE_SESSION_KEY"] != null)
                {
                    name = ConfigurationManager.AppSettings["LANGUAGE_SESSION_KEY"];
                }
                return name;
            }
        }

        public static List<string> LANGUAGE_SESSION_VALUE
        {

            get
            {
                var allowLangs = new List<string>() { "en" };
                if (ConfigurationManager.AppSettings["ALLOW_LANG"] != null)
                {
                    var allowLangStr = ConfigurationManager.AppSettings["ALLOW_LANG"];
                    if (!string.IsNullOrWhiteSpace(allowLangStr))
                    {
                        allowLangs = allowLangStr.Split(',').ToList();

                    }
                }
                return allowLangs;
            }
        }

        public static string GetFullLang(string lang)
        {
            var defaultLang = "en-US";
            if (lang == "en") return defaultLang;
            else if (lang == "ar") return "ar-OM";
            else
            {
                return defaultLang;
            }

        }
        public static IEnumerable<string> SupportedLanguageCodes => SupportedLanguages.Keys;

        public static string GetLanguageDisplayName(string languageCode)
        {
            return SupportedLanguages.ContainsKey(languageCode)
                ? SupportedLanguages[languageCode]
                : languageCode;
        }

        public static bool IsLanguageSupported(string languageCode)
        {
            return SupportedLanguages.ContainsKey(languageCode);
        }

        public static string DefaultLanguage => LocalizationHelper.DEFAULT_LANGUAGE;

        public static CultureInfo CurrentCulture => Thread.CurrentThread.CurrentUICulture;

        public static string CurrentLanguageCode => CurrentCulture.TwoLetterISOLanguageName;

        //public static void SetCulture(string languageCode)
        //{
        //    if (!IsLanguageSupported(languageCode))
        //    {
        //        languageCode = DefaultLanguage;
        //    }

        //    LocalizationHelper.SetCurrentCulture(languageCode);
        //}

        public static void SaveLanguageCookie(this HttpContext context, string languageCode)
        {
            try
            {
                var cookie = new HttpCookie(LANGUAGE_COOKIE_NAME, languageCode)
                {
                    Expires = DateTime.Now.AddYears(5), // Cookie expires in 1 year
                    HttpOnly = true, // Security: prevent access from JavaScript
                    Secure = context.Request.IsSecureConnection, // Use secure flag if HTTPS
                    SameSite = SameSiteMode.Lax, // CSRF protection
                    Path = "/" // Available for entire application
                };

                // Add or update the cookie
                context.Response.Cookies.Add(cookie);

                System.Diagnostics.Debug.WriteLine($"Language cookie saved: {languageCode}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to save language cookie: {ex.Message}");
            }
        }
        public static string CurrentLang
        {
            get
            {
                var allowLangs = new List<string> { "ar", "en" };
                var code = "en";
                var req = HttpContext.Current.Request;
                if (req.Cookies[CultureManager.LANGUAGE_COOKIE_NAME] != null)
                {
                    var cookieCode = req.Cookies[CultureManager.LANGUAGE_COOKIE_NAME].Value;
                    if (allowLangs.Contains(cookieCode))
                    {
                        code = cookieCode;
                    }
                }
                return code;
            }
        }


        public static void SetCurrentCulture(string languageCode)
        {
            try
            {
                var culture = new CultureInfo(languageCode);
                Thread.CurrentThread.CurrentCulture = culture;
                Thread.CurrentThread.CurrentUICulture = culture;
            }
            catch (Exception)
            {
                // If invalid culture, set to default
                SetCurrentCulture(DefaultLanguage);
            }
        }

        public static void SetCurrentThreadCulture()
        {


            var lang = GetFullLang(CurrentLang);
            System.Threading.Thread.CurrentThread.CurrentCulture =
                new System.Globalization.CultureInfo(lang);
            System.Threading.Thread.CurrentThread.CurrentUICulture =
                new System.Globalization.CultureInfo(lang);
        }
    }
}