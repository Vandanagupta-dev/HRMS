using HR.DataBase;
using HR.SharedService;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace HR.CalibreWebSol
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            QueryStringModule.BeginRequest();
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetValidUntilExpires(false);
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);
            Response.Cache.SetNoStore();
        }
        protected void Application_Error(object sender, EventArgs e)
        {
            HRDataEntities db = new HRDataEntities();
            try
            {
                var objErr = Server.GetLastError().GetBaseException();
                var parameter = new object[] { objErr.Message, Request.Url.ToString(), Request.ServerVariables["REMOTE_ADDR"].ToString() };
                var result = db.Database.SqlQuery<int>("SP_InsertPageErrorLog {0},{1},{2}", parameter).FirstOrDefault();
            }
            catch (Exception)
            {

            }
        }
        protected void Application_PreSendRequestHeaders()
        {
            Response.Headers.Remove("Server");
            Response.Headers.Remove("X-AspNet-Version");
            Response.Headers.Remove("X-AspNetMvc-Version");
            Response.Headers.Remove("X-Powered-By");
        }
    }
}
