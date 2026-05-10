using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.IO;
namespace HR.DBService
{
    public class UploadFile
    {
        static string OneDrive_HR = PhysicalFilePath.OneDrive_HR;
        public static string UploadOnlyPDFandExcel(HttpPostedFileBase fileUpload, string MapPath, string InputFolder, string fileType)
        {
            string fileName;
            try
            {
                String Time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string extension = Path.GetExtension(fileUpload.FileName).ToLower();
                fileName = fileType + Time + extension;
                var uploadFilePath = MapPath + "\\" + InputFolder + "\\" + fileName;
                var uploadFilePath_OneDrive = OneDrive_HR + "\\" + InputFolder + "\\" + fileName;

                var avaialbeFormats = ".pdf";

                if (!avaialbeFormats.Contains(Path.GetExtension(fileName).ToLower()))
                    return "Please select upload only pdf file.";

                if (fileName == string.Empty)
                    return "You have not selected file for uploading.";


                if (fileUpload != null)
                {
                    fileUpload.SaveAs(uploadFilePath);
                    if (uploadFilePath != uploadFilePath_OneDrive)
                    {
                        fileUpload.SaveAs(uploadFilePath_OneDrive);
                    }
                }
                return fileName;
            }
            catch
            {
                throw;
            }
        }
        public static string UploadOnlyImage(HttpPostedFileBase fileUpload, string MapPath, string InputFolder, string fileType)
        {
            string fileName;

            try
            {
                String Time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string extension = Path.GetExtension(fileUpload.FileName).ToLower();
                fileName = fileType + Time + extension;
                var uploadFilePath = MapPath + "\\" + InputFolder + "\\" + fileName;
                var uploadFilePath_OneDrive = OneDrive_HR + "\\" + InputFolder + "\\" + fileName;

                var avaialbeFormats = ".jpg,.gif,.png,.jpeg,.JPG,.GIF,.PNG,.JPEG,.bmp,.BMP";

                if (!avaialbeFormats.Contains(Path.GetExtension(fileName).ToLower()))
                    return String.Format("The file to be uploaded should be in {0} format.", avaialbeFormats);

                if (fileName == string.Empty)
                    return "You have not selected file for uploading.";


                if (fileUpload != null)
                {
                    fileUpload.SaveAs(uploadFilePath);
                    if (uploadFilePath != uploadFilePath_OneDrive)
                    {
                        fileUpload.SaveAs(uploadFilePath_OneDrive);
                    }
                }
                return fileName;
            }
            catch
            {
                throw;
            }
        }
        public static string UploadAnyDocument(HttpPostedFileBase fileUpload, string MapPath, string InputFolder, string FileType)
        {
            string fileName;
            try
            {
                String Time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string extension = Path.GetExtension(fileUpload.FileName).ToLower();
                fileName = FileType + Time + extension;
                var uploadFilePath = MapPath + InputFolder + "\\" + fileName;
                var uploadFilePath_OneDrive = OneDrive_HR + InputFolder + "\\" + fileName;
                if (fileName == string.Empty)
                    return "You have not selected file for uploading.";


                if (fileUpload != null)
                {
                    fileUpload.SaveAs(uploadFilePath);
                    if (uploadFilePath != uploadFilePath_OneDrive)
                    {
                        fileUpload.SaveAs(uploadFilePath_OneDrive);
                    }
                }
                return fileName;
            }
            catch
            {
                throw;
            }
        }
        public static string UploadZipFile(HttpPostedFileBase fileUpload, string MapPath, string InputFolder, string fileType)
        {
            string fileName;

            try
            {
                String Time = DateTime.Now.ToString("yyyyMMddHHmmssffff");
                string extension = Path.GetExtension(fileUpload.FileName).ToLower();
                fileName = fileType + Time + extension;
                var uploadFilePath = MapPath + "\\" + InputFolder + "\\" + fileName;
                var uploadFilePath_OneDrive = OneDrive_HR + "\\" + InputFolder + "\\" + fileName;
                if (fileName == string.Empty)
                    return "You have not selected file for uploading.";
                if (File.Exists(uploadFilePath))
                    return "The file '{0}' already exists. Please change the file name.";

                if (fileUpload != null)
                {
                    fileUpload.SaveAs(uploadFilePath);
                    if (uploadFilePath != uploadFilePath_OneDrive)
                    {
                        fileUpload.SaveAs(uploadFilePath_OneDrive);
                    }
                }
                return fileName;
            }
            catch
            {
                throw;
            }



        }
        public static string UploadAnyDocumentWithFileName(HttpPostedFileBase fileUpload, string MapPath, string InputFolder, string fileName)
        {
            try
            {
                var uploadFilePath = MapPath + InputFolder + "\\" + fileName;
                var uploadFilePath_OneDrive = OneDrive_HR + InputFolder + "\\" + fileName;
                if (fileName == string.Empty)
                    return "You have not selected file for uploading.";


                if (fileUpload != null)
                {
                    fileUpload.SaveAs(uploadFilePath);
                    if (uploadFilePath != uploadFilePath_OneDrive)
                    {
                        fileUpload.SaveAs(uploadFilePath_OneDrive);
                    }
                }
                return fileName;
            }
            catch
            {
                throw;
            }
        }
    }
}
