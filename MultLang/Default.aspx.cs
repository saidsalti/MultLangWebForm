using MultLang.Base;
using Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace MultLang
{
    public partial class _Default : BasePage
    {
        protected string LocalResourceValue
        {
            get { return GetLocalResourceObject("KeyName").ToString(); }
        }
        
        protected override void InitializeCulture()
        {
            base.InitializeCulture();
            
        }
        protected void Page_Load(object sender, EventArgs e)
        {
             
        }
    }
}