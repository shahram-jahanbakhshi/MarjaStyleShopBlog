using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace MarjaStyleShopBlog
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }

        protected void Application_BeginRequest()
        {
            
            if (Request.Cookies["lang"] != null)
            {
                if(Request.Cookies["lang"].Value != null)
                {
                    string langg = Request.Cookies["lang"].Value.ToString();
                    Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture(langg);
                    Thread.CurrentThread.CurrentUICulture = new CultureInfo(langg);
                }
            }
            else
            {
                Response.Cookies["lang"].Value = "en";
                Response.Cookies["lang"].Expires = DateTime.Now.AddDays(365);
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en");
                Thread.CurrentThread.CurrentUICulture = new CultureInfo("en");
            }
        }
    }
}
