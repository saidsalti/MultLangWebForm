using MultLang.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

namespace MultLang.Base
{
    public abstract class LocalizedPage:Page
    {
        protected string CurrentLanguage => CultureManager.CurrentLanguageCode;


        protected string GetString(string key)
        {
            return Resources.Common.ResourceManager.GetString(key, System.Threading.Thread.CurrentThread.CurrentUICulture);
        }

    }
}