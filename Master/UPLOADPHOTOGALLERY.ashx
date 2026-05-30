<%@ WebHandler Language="C#" Class="UPLOADPHOTOGALLERY" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;

public class UPLOADPHOTOGALLERY : IHttpHandler {

    public void ProcessRequest(HttpContext context)
    {
        string Result = "Error";
        if (context.Request.Files.Count > 0)
        {
            HttpFileCollection httpfile = context.Request.Files;
            for (int i = 0; i < httpfile.Count; i++)
            {


                string Dname = context.Server.MapPath("..\\Images\\Gallery\\"); //+ context.Session["UserName"].ToString().Trim();
                string strFileName = System.DateTime.Now.ToString("ddMMyyhhmmss") + Path.GetFileName(context.Request.Files[i].FileName);
                string strExtension = Path.GetExtension(context.Request.Files[i].FileName).ToLower();
                string strSaveLocation = Dname + "\\" + strFileName;
                if (System.IO.File.Exists(strSaveLocation))
                {
                    Result = "Error";
                }
                else
                {
                    context.Request.Files[i].SaveAs(strSaveLocation);
                }

                Result = strFileName;
            }
        }

        context.Response.ContentType = "text/plain";
        context.Response.Write(Result);
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}