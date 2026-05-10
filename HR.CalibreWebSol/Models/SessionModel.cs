using HR.SharedService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
namespace HR.CalibreWebSol.Models
{
    public class SessionTimeoutAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            HttpContext ctx = HttpContext.Current;            

            if (HttpContext.Current.Session["UserID"] == null)
            {
                string ByMailUrl = "";
                string query = QueryStringModule.ExtractQuery(ctx.Request.RawUrl);
                if (query.StartsWith(QueryStringModule.PARAMETER_NAME, StringComparison.OrdinalIgnoreCase))
                {
                    string rawQuery = query.Replace(QueryStringModule.PARAMETER_NAME, string.Empty);
                    string decryptedQuery = QueryStringModule.Decrypt(rawQuery);
                    ByMailUrl = HttpUtility.ParseQueryString(decryptedQuery).Get("ByMailUrl");                    
                }
                if (ByMailUrl == "Yes")
                {
                    filterContext.Result = new RedirectResult("~/?" + query);
                }
                else
                {
                    filterContext.Result = new RedirectResult("~/Home/SessionOut");
                }
                return;
            }
            base.OnActionExecuting(filterContext);
        }        
    }
}