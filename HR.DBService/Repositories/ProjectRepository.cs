using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.Configuration;
using System.Collections;
using System.Security.Cryptography;
using System.Globalization;
using HRModel;
using HR.DataBase;
using HR.SharedService;
using HRModel.ProfileInfo;
using System.Data.Entity;
using HRModel.Admin;
using System.Web.Mvc;
using HRModel.GSTR;
using HRModel.Project;

namespace HR.DBService.Repositories
{
    public class ProjectRepository
    {
        IFormatProvider culture = new CultureInfo("en-GB", true);
        HRDataEntities db = new HRDataEntities();
        string result = string.Empty;
        #region Project
        public ProjectModel GetProject(ProjectModel obj)
        {
            obj.ActiveEmployeeList = (from s in db.Sp_GetActiveEmployee().ToList()
                                      select new GetActiveEmployee
                                        {
                                            EmpId = s.EmpId,
                                            EmpName = s.EmpName
                                        }).ToList();
            if (obj.btnsearch == "Search")
            {
                var parameters = new object[] { obj.SearchEmpId, obj.SearchClientName, obj.SearchProjectName, obj.SearchProjectStatus };
                obj.ProjectDetailsList = (from s in db.Database.SqlQuery<ProjectEList>("SP_Get_ProjectListForReport {0},{1},{2},{3}", parameters).ToList()
                                          select new ProjectEList
                                          {
                                              ProjectId = s.ProjectId,
                                              ProjectStatus = s.ProjectStatus,
                                              ProjectName = s.ProjectName,
                                              ClientName = s.ClientName,
                                              ProjectDescription = s.ProjectDescription,
                                              AssignEmpName = s.AssignEmpName,
                                              LastUpdateWithBy = s.LastUpdateWithBy
                                          }).ToList();
            }
            return obj;
        }         
        #endregion             
    }
}
