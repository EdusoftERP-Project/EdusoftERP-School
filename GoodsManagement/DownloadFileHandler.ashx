    <%@ WebHandler Language="C#" Class="DownloadFileHandler" %>

using System;
using System.Web;
using System.IO;
public class DownloadFileHandler : IHttpHandler {
    OperationClass opration = new OperationClass();
    public void ProcessRequest (HttpContext context) {
       
        
        string FileName = context.Request.QueryString[0];
        string user= context.Request.QueryString[1];
        string FullFilePath = context.Server.MapPath("..\\reportfiles\\" +user + "\\" + FileName);// + Convert.ToString(context.Session["FileName"]));
        //string FullFilePath = context.Server.MapPath("..\\reportfiles\\result.doc");// + Convert.ToString(context.Session["FileName"]));
        if (FullFilePath != "")
        {
            
            FileInfo file = new FileInfo(FullFilePath);

            if (file.Exists)
            {
                context.Response.ContentType = opration.ReturnExtension(file.Extension.ToLower());
                context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + file.Name + "\"");
                context.Response.AddHeader("Content-Length", file.Length.ToString());
                context.Response.WriteFile(file.FullName);
                context.Response.End();
            }
        }
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}