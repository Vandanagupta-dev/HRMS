using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace HR.CalibreWebSol.Controllers
{
    public class ApplicationController<TSource, TSource1> : Controller
    {
        private const string LogOnSession = "LogOnSession";
        private const string LogOnSessionOffice = "LogOnSessionOffice";

        protected TSource GetLogOnSessionModel()
        {
            return (TSource)this.Session[LogOnSession];
        }
        public TSource UserEntity
        {
            get
            {
                return (TSource)GetLogOnSessionModel();
            }
        }
        protected void SetLogOnSessionModel(TSource usermodel, TSource1 officemodel)
        {
            Session[LogOnSession] = usermodel;
            Session[LogOnSessionOffice] = officemodel;
        }
        protected TSource1 GetLogOnSessionModel1()
        {
            return (TSource1)this.Session[LogOnSessionOffice];
        }
        public TSource1 OfficeEntity
        {
            get
            {
                return (TSource1)GetLogOnSessionModel1();
            }
        }
        protected bool HasSession()
        {
            return Session[LogOnSession] != null;
        }
        protected void AbandonSession()
        {
            if (HasSession())
            {
                Session.Abandon();
            }
        }


    }
}