using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using HR.SharedService;
using System.Globalization;
using NReco.PdfGenerator;
using HR.DataBase;
using System.IO;

namespace HR.CalibreWebSol.Controllers
{
    public class PDFController : Controller
    {
        HRDataEntities HRDB = new HRDataEntities();
        IFormatProvider culture = new CultureInfo("en-GB", true);
        public JsonResult printpdf(string Id, string ReportName, string UrL, string Orientation)
        {
            String htmlText = Id.ToString();
            string Filename = ReportName;
            Session["htmlText"] = htmlText;
            Session["PageUrl"] = UrL;
            Session["Orientation"] = Orientation;
            string baseUrl = Request.Url.Scheme + @"://" + Request.Url.Authority;
            return Json(baseUrl + "/PDF/Export?ReportName=" + ReportName, JsonRequestBehavior.AllowGet);
        }
        public FileStreamResult Export(string ReportName)
        {
            string InpuData = Session["htmlText"].ToString();

            string PageType = (Session["Orientation"] == null ? "" : Session["Orientation"]).ToString();
            if (string.IsNullOrEmpty(InpuData))
                InpuData = "Some Error occured.Content not found.Please try again.";

            string appPath = HttpContext.Request.PhysicalApplicationPath;

            var htmlContent = InpuData.Replace("AppPath", appPath);
            var pdfDoc = new NReco.PdfGenerator.HtmlToPdfConverter(); //created an object of HtmlToPdfConverter class.

            if (PageType == "Landscape")
                pdfDoc.Orientation = PageOrientation.Landscape;
            else if (PageType == "Portrait")
                pdfDoc.Orientation = PageOrientation.Portrait;
            else
                pdfDoc.Orientation = PageOrientation.Portrait;

            pdfDoc.Size = PageSize.A4;
            PageMargins pageMargins = new PageMargins();
            pageMargins.Bottom = 05;
            pageMargins.Left = 15;
            pageMargins.Right = 05;
            pageMargins.Top = 05;
            pdfDoc.Margins = pageMargins;

            //pdfDoc.PageHeaderHtml = @"<div style='float:right;'>  System generated on: " + DateTime.Now.ToString("dd-MM-yyyy hh:MM tt") + "</div>";
            //pdfDoc.PageFooterHtml = "<div style='float:right;'>  Page <span class='page'></span> of  <span class='topage'></span></div>";
            //pdfDoc.PageFooterHtml = "<div style='float:right;'>  " + Session["PageUrl"].ToString() + "</div>";
            //pdfDoc.PageFooterHtml = "<div style='text-align:center;font-size:20px'>This is system generated Report</div>";
            var pdfBytes = pdfDoc.GeneratePdf(htmlContent);
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=" + ReportName + ".pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            HttpContext.Response.BinaryWrite(pdfBytes);
            HttpContext.Response.End();

            return new FileStreamResult(Response.OutputStream, "application/pdf");
        }
        [HttpPost, ValidateInput(false)]
        public ActionResult exportexcel(string Id, string ReportName)
        {
            String htmlText = Id.ToString();
            string Filename = ReportName;
            Session["htmlTextNew"] = htmlText;
            string baseUrl = Request.Url.Scheme + @"://" + Request.Url.Authority;
            return Json(baseUrl + "/PDF/exportexcel1?ReportName=" + ReportName, JsonRequestBehavior.AllowGet);
        }
        public FileStreamResult exportexcel1(string ReportName)
        {
            string InpuData = Session["htmlTextNew"].ToString();

            Response.ClearContent();
            Response.ClearHeaders();
            Response.BufferOutput = true;
            Response.ContentType = "application/excel";
            Response.AddHeader("Content-Disposition", "attachment; filename=" + ReportName + ".xls");
            Response.Write(InpuData);
            Response.Flush();
            Response.Close();
            Response.End();

            return new FileStreamResult(Response.OutputStream, "application/excel");
        }
        public string SavePdfWithFileNameUsingController(string htmlText, string FolderName, string Filename)
        {
            string htmlContent = htmlText.Replace("\n", "");


            var pdfDoc = new NReco.PdfGenerator.HtmlToPdfConverter(); //created an object of HtmlToPdfConverter class.

            pdfDoc.Orientation = PageOrientation.Portrait;

            pdfDoc.Size = NReco.PdfGenerator.PageSize.A4;
            PageMargins pageMargins = new PageMargins();
            //pageMargins.Bottom = 05;
            //pageMargins.Left = 15;
            //pageMargins.Right = 05;
            //pageMargins.Top = 05;
            pdfDoc.Margins = pageMargins;

            var pdfBytes = pdfDoc.GeneratePdf(htmlContent);
            MemoryStream ms = new MemoryStream(pdfBytes);
            string path = DBService.PhysicalFilePath.PathName + FolderName + @"\" + Filename;
            FileStream file = new FileStream(path, FileMode.Create, FileAccess.Write);
            ms.WriteTo(file);
            file.Close();
            ms.Close();

            return Filename;
        }
    }
}