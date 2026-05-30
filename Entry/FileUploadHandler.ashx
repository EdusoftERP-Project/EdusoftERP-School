<%@ WebHandler Language="C#" Class="FileUploadHandler" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;

public class FileUploadHandler : IHttpHandler {

    //public void ProcessRequest(HttpContext context)
    //{
    //    string Result = "Error";
    //    if (context.Request.Files.Count > 0)
    //    {
    //        HttpFileCollection httpfile = context.Request.Files;
    //        for (int i = 0; i < httpfile.Count; i++)
    //        {
    //            HttpPostedFile file = httpfile[i];
    //            //string strFileName = System.DateTime.Now.ToString("ddMMyyhhmmss") + Path.GetFileName(context.Request.Files[0].FileName);
    //            string strFileName = Path.GetFileName(httpfile[i].FileName);//IMG_0004.jpg
    //            string strExtension = Path.GetExtension(httpfile[i].FileName).ToLower();
    //            string fname = context.Server.MapPath("~/Images/Student/" + System.DateTime.Now.ToString("ddMMyyhhmmss")+"" + file.FileName);
    //            file.SaveAs(fname);
    //            //context.Session["FilePath"] = fname;
    //            //context.Session["FileName"] = strFileName;
    //            Result = "Success";


    //            //string Dname = context.Server.MapPath("..\\Images\\Student\\"); //+ context.Session["UserName"].ToString().Trim();
    //            //string strFileName = System.DateTime.Now.ToString("ddMMyyhhmmss") + Path.GetFileName(context.Request.Files[0].FileName);
    //            //string strExtension = Path.GetExtension(context.Request.Files[0].FileName).ToLower();
    //            //string strSaveLocation = Dname + "\\" + strFileName;
    //            //context.Request.Files[0].SaveAs(strSaveLocation);
    //            //context.Session["FilePath"] = strSaveLocation;
    //            //context.Session["FileName"] = strFileName;

    //            //Result = "success_" + strFileName;
    //        }
    //    }

    //    context.Response.ContentType = "text/plain";
    //    context.Response.Write(Result);
    //}


    public void ProcessRequest(HttpContext context)
    {
        string Result = "Error";
        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection httpfile = context.Request.Files;
            for (int i = 0; i < httpfile.Count; i++)
            {
                //HttpPostedFile file = httpfile[i];
                //string strFileName = Path.GetFileName(httpfile[i].FileName);//IMG_0004.jpg
                //string strExtension = Path.GetExtension(httpfile[i].FileName).ToLower();
                ////string fname = context.Server.MapPath("~/Images/Student/" + file.FileName);
                //string fname = context.Server.MapPath("~/Images/Student/" + strFileName);
                //if (System.IO.File.Exists(fname))
                //{
                //    Result = "Error";
                //}
                //else
                //{
                //    file.SaveAs(fname);
                //    Result = "Success";
                //}
                //context.Session["FilePath"] = fname;
                //context.Session["FileName"] = strFileName;

                //Result = "Success";

                string Dname = context.Server.MapPath("..\\Images\\Student\\"); //+ context.Session["UserName"].ToString().Trim();
                string strFileName = Path.GetFileName(context.Request.Files[i].FileName)+".jpg";
                // string strFileName = System.DateTime.Now.ToString("ddMMyyhhmmss") + Path.GetFileName(context.Request.Files[i].FileName);
                string strExtension = Path.GetExtension(context.Request.Files[i].FileName).ToLower();
                string strSaveLocation = Dname + "\\" + strFileName;
                if (System.IO.File.Exists(strSaveLocation))
                {
                    Result = "Error";
                    System.IO.File.Delete(strSaveLocation);
                    context.Request.Files[i].SaveAs(strSaveLocation);
                }
                else
                {
                    context.Request.Files[i].SaveAs(strSaveLocation);
                }

                //context.Session["FilePath"] = strSaveLocation;
                //context.Session["FileName"] = strFileName;

                Result = strFileName;
            }
        }

        context.Response.ContentType = "text/plain";
        context.Response.Write(Result);
    }



    //public void ProcessRequest(HttpContext context)
    //{
    //    string strResponse = "error";
    //    try
    //    {

    //        string Dname = context.Server.MapPath("..\\Images\\Student\\"); //+ context.Session["UserName"].ToString().Trim();
    //        if (!Directory.Exists(Dname))
    //        {
    //            Directory.CreateDirectory(Dname);
    //        }
    //        string strFileName = System.DateTime.Now.ToString("ddMMyyhhmmss") + Path.GetFileName(context.Request.Files[0].FileName);
    //        string strExtension = Path.GetExtension(context.Request.Files[0].FileName).ToLower();
    //        string strSaveLocation = Dname + "\\" + strFileName;
    //        context.Request.Files[0].SaveAs(strSaveLocation);
    //        context.Session["FilePath"] = strSaveLocation;
    //        context.Session["FileName"] = strFileName;

    //        strResponse = "success_" + strFileName;
    //    }
    //    catch
    //    {

    //    }

    //    context.Response.ContentType = "text/plain";
    //    context.Response.Write(strResponse);
    //}
    public bool IsReusable {
        get {
            return false;
        }
    }

}