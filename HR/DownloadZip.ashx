<%@ WebHandler Language="C#" Class="DownloadZip" %>

using System;
using System.Web;
using System.IO;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;

public class DownloadZip : IHttpHandler
{
    public void ProcessRequest(HttpContext context)
    {
        string filePath = context.Server.MapPath("~/TempDownloads/Staff/StaffPhotos.zip");

        if (File.Exists(filePath))
        {
            context.Response.ContentType = "application/zip";
            context.Response.AddHeader("Content-Disposition", "attachment; filename=StaffPhotos.zip");
            context.Response.TransmitFile(filePath);
            context.Response.Flush();

            // ✅ Clean temp folder after sending
            ClearTempZipDirectory(context);
        }
        else
        {
            context.Response.StatusCode = 404;
            context.Response.Write("File not found.");
        }
    }

    private void ClearTempZipDirectory(HttpContext context)
    {
        try
        {
            string downloadDir = context.Server.MapPath("~/TempDownloads/Staff/");

            if (Directory.Exists(downloadDir))
            {
                foreach (string file in Directory.GetFiles(downloadDir))
                {
                    try { File.Delete(file); }
                    catch { /* ignore if file is locked */ }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error clearing temp zip directory: " + ex);
        }
    }

    public bool IsReusable { get { return false; } }
}
