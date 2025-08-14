using MultLang.Helper;
using Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MultLang
{
    public partial class SiteMaster : MasterPage
    {
        public string CurrentLanguage { get { return Common.CurrentLangName; } }
        protected void Page_Load(object sender, EventArgs e)
        {
            btnLang.Text = CurrentLanguage;
        }

        protected void btnLang_Click(object sender, EventArgs e)
        {
            var currentLang = CultureManager.CurrentLang;
            if (currentLang == CultureManager.DefaultLanguage)
            {
                HttpContext.Current.SaveLanguageCookie("ar");
            }
            else
            {
                HttpContext.Current.SaveLanguageCookie(CultureManager.DefaultLanguage);
            }

            // Redirect to the same page to apply language change immediately
            Response.Redirect(Request.RawUrl);
        }
    }
}