<%@ WebHandler Language="C#" Class="DownloadFileHandler" %>

using System;
using System.Web;
using System.IO;

public class DownloadFileHandler : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        try
        {
            // ✅ QueryString[0] → "FileName" parameter
            string FileName = context.Request.QueryString["FileName"];
            if (string.IsNullOrEmpty(FileName))
            {
                // Fallback: POST fileId
                FileName = context.Request.Form["fileId"];
            }

            string FullFilePath = context.Server.MapPath("../reportfiles/" + FileName);
            
            if (File.Exists(FullFilePath))
            {
                FileInfo file = new FileInfo(FullFilePath);
                context.Response.ContentType = "application/pdf";  // Fixed for PDF
                context.Response.AddHeader("Content-Disposition", "attachment; filename=\"" + file.Name + "\"");
                context.Response.AddHeader("Content-Length", file.Length.ToString());
                context.Response.TransmitFile(file.FullName);
                context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                context.Response.Write("File not found: " + FileName);
            }
        }
        catch (Exception ex)
        {
            context.Response.Write("Error: " + ex.Message);
        }
    }

    public bool IsReusable { get { return false; } }
}
