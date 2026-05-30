<%@ WebHandler Language="C#" Class="FileHandler" CodeBehind="FileHandler.ashx.cs" %>
using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;

using System.Web.SessionState; 

public class FileHandler : IHttpHandler,IReadOnlySessionState,IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        string strResponse = "error";
        try
        {

            string Dname = context.Server.MapPath("..\\TeacherAssigment\\Homework\\"); //+ context.Session["UserName"].ToString().Trim();
            if (!Directory.Exists(Dname))
            {
                Directory.CreateDirectory(Dname);
            }
            string strFileName = Path.GetFileName(context.Request.Files[0].FileName);//IMG_0004.jpg
            string strExtension = Path.GetExtension(context.Request.Files[0].FileName).ToLower();
            string strSaveLocation = Dname + "\\" + strFileName;
            context.Request.Files[0].SaveAs(strSaveLocation);//D:\Sagar\19022016 Tulip\Tulip\Images\Student\\IMG_0004.jpg
            
            context.Session["FilePath"] = strSaveLocation;
            context.Session["FileName"] = strFileName;
           
            strResponse = "success";
        }
        catch
        {

        }

        context.Response.ContentType = "text/plain";
        context.Response.Write(strResponse);
    }

    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}
