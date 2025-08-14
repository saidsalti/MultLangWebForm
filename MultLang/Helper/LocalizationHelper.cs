using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Threading;
using System.Web;

namespace MultLang.Helper
{
    public static class LocalizationHelper
    {
        // Default language codes
        public const string DEFAULT_LANGUAGE = "en";
        public const string ARABIC_LANGUAGE = "ar";

        /// <summary>
        /// Gets the current culture language code
        /// </summary>
        public static string CurrentLanguage
        {
            get
            {
                return Thread.CurrentThread.CurrentUICulture.TwoLetterISOLanguageName;
            }
        }

        /// <summary>
        /// Gets a localized string by key
        /// </summary>
        /// <param name="key">Resource key</param>
        /// <returns>Localized string</returns>
        public static string GetString( this ResourceManager resourceManager, string key)
        {
            try
            {
                return resourceManager.GetString(key, Thread.CurrentThread.CurrentUICulture);
            }
            catch
            {
                return key; // Return key if translation not found
            }
        }

        /// <summary>
        /// Gets a localized string by key with specific culture
       
        /// </summary>
        /// <param name="key">Resource key</param>
        /// <param name="languageCode">Language code (en, ar)</param>
        /// <returns>Localized string</returns>
        public static string GetString(this ResourceManager resourceManager, string key, string languageCode)
        {
            try
            {
                var culture = new CultureInfo(languageCode);
                return resourceManager.GetString(key, culture);
            }
            catch
            {
                return key; // Return key if translation not found
            }
        }

        /// <summary>
        /// Sets the current culture for the application
       
        /// </summary>
        /// <param name="languageCode">Language code (en, ar)</param>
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
                SetCurrentCulture(DEFAULT_LANGUAGE);
            }
        }

        /// <summary>
        /// Checks if the current language is Right-to-Left
      
        /// </summary>
        /// <returns>True if RTL, false otherwise</returns>
        public static bool IsRightToLeft()
        {
            return CurrentLanguage == ARABIC_LANGUAGE;
        }

        /// <summary>
        /// Checks if the current language is Right-to-Left for specific language
       
        /// <param name="languageCode">Language code</param>
        /// <returns>True if RTL, false otherwise</returns>
        public static bool IsRightToLeft(string languageCode)
        {
            return languageCode == ARABIC_LANGUAGE;
        }

        /// <summary>
        /// Gets the CSS direction class for current language
      
        /// </summary>
        /// <returns>"rtl" or "ltr"</returns>
        public static string GetDirectionClass()
        {
            return IsRightToLeft() ? "rtl" : "ltr";
        }

        /// <summary>
        /// Gets the opposite language of the current one
       
        /// </summary>
        /// <returns>Language code</returns>
        public static string GetOppositeLanguage()
        {
            return CurrentLanguage == ARABIC_LANGUAGE ? DEFAULT_LANGUAGE : ARABIC_LANGUAGE;
        }
    }
}