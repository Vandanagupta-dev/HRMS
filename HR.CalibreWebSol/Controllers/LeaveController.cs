using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HRModel;
using HR.DataBase;
using HR.DBService;
using HR.SharedService;
using System.Web.Security;
using HRModel.ProfileInfo;
using System.Globalization;
using System.Web.Routing;
using System.Data.Entity;
using HRModel.Login;
using HR.CalibreWebSol.Models;
namespace HR.CalibreWebSol.Controllers
{
    [SessionTimeout]
    public class LeaveController : ApplicationController<UserDetail_Entity, Role>
    {
        // GET: Attendance
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();
        // GET: Leave
        public ActionResult AddLeave()
        {
            return View();
        }
    }
}