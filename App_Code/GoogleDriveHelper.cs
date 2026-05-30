using Google.Apis.Auth.OAuth2;
using Google.Apis.Drive.v3;
using Google.Apis.Drive.v3.Data;
using Google.Apis.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;

public static class GoogleDriveHelper
{
    private static readonly string ClientId = "1075751128728-gej1mtj7g3hrhgq2ume5inj5o8ktpeoo.apps.googleusercontent.com";
    private static readonly string ClientSecret = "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";

    public static DriveService GetDriveService()
    {
        string[] scopes = { DriveService.Scope.Drive };
        ClientSecrets secrets = new ClientSecrets() { ClientId = ClientId, ClientSecret = ClientSecret };
        var credential = GoogleWebAuthorizationBroker.AuthorizeAsync(secrets, scopes, "user", CancellationToken.None).Result;
        return new DriveService(new BaseClientService.Initializer()
        {
            HttpClientInitializer = credential,
            ApplicationName = "EdusoftERP"
        });
    }

    public static string UploadFileToGoogleDrive(string filepath, string filename, string folderName = "")
    {
        string result = "0";
        try
        {
            string filePath = HttpContext.Current.Server.MapPath(filepath);
            if (!System.IO.File.Exists(filePath)) return "0";

            var service = GetDriveService();
            string edusoftFolderId = GetOrCreateFolder(service, "EdusoftERP");
            string otherFolderId = GetOrCreateFolderInParent(service, "Other", edusoftFolderId);
            string targetFolderId = otherFolderId;

            var fileMetadata = new Google.Apis.Drive.v3.Data.File() { Name = filename };
            fileMetadata.Parents = new List<string>() { targetFolderId };

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                string mimeType = GetMimeType(filename);
                var request = service.Files.Create(fileMetadata, stream, mimeType);
                request.Fields = "id,webViewLink";
                request.Upload();
                var uploadedFile = request.ResponseBody;

                service.Permissions.Create(new Permission() { Type = "anyone", Role = "reader" }, uploadedFile.Id).Execute();
                result = uploadedFile.WebViewLink;
            }
        }
        catch (Exception ex)
        {
            result = "0|" + ex.Message;
        }
        return result;
    }

    public static string UpdateFileWithDelete(string dbFileName, string newFilePath, string newFileName)
    {
        string result = "0";
        try
        {
            string physicalPath = HttpContext.Current.Server.MapPath(newFilePath);
            if (!System.IO.File.Exists(physicalPath)) return "0";

            var service = GetDriveService();
            string edusoftFolderId = GetOrCreateFolder(service, "EdusoftERP");
            string otherFolderId = GetOrCreateFolderInParent(service, "Other", edusoftFolderId);

            // 1. OLD file dhundo aur delete
            string targetFileId = FindFileInFolder(service, dbFileName, otherFolderId);
            if (!string.IsNullOrEmpty(targetFileId))
                service.Files.Delete(targetFileId).Execute();

            // 2. NEW file upload
            var fileMetadata = new Google.Apis.Drive.v3.Data.File() { Name = newFileName };
            fileMetadata.Parents = new List<string>() { otherFolderId };

            using (var stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read))
            {
                string mimeType = GetMimeType(newFileName);
                var request = service.Files.Create(fileMetadata, stream, mimeType);
                request.Fields = "id,webViewLink";
                request.Upload();
                var uploadedFile = request.ResponseBody;

                service.Permissions.Create(new Permission() { Type = "anyone", Role = "reader" }, uploadedFile.Id).Execute();
                result = uploadedFile.WebViewLink;
            }
        }
        catch (Exception ex)
        {
            result = "0|" + ex.Message;
        }
        return result;
    }

    public static string GetOrCreateFolder(DriveService service, string folderName)
    {
        var folderList = service.Files.List();
        folderList.Q = "name='" + folderName + "' and mimeType='application/vnd.google-apps.folder' and trashed=false";
        folderList.Fields = "files(id)";
        var folders = folderList.Execute();

        if (folders.Files != null && folders.Files.Count > 0)
            return folders.Files[0].Id;

        var newFolder = service.Files.Create(new Google.Apis.Drive.v3.Data.File()
        {
            Name = folderName,
            MimeType = "application/vnd.google-apps.folder"
        }).Execute();
        return newFolder.Id;
    }

    public static string GetOrCreateFolderInParent(DriveService service, string folderName, string parentId)
    {
        var folderList = service.Files.List();
        folderList.Q = "'" + parentId + "' in parents and name='" + folderName + "' and mimeType='application/vnd.google-apps.folder' and trashed=false";
        folderList.Fields = "files(id)";
        var folders = folderList.Execute();

        if (folders.Files != null && folders.Files.Count > 0)
            return folders.Files[0].Id;

        var newFolder = service.Files.Create(new Google.Apis.Drive.v3.Data.File()
        {
            Name = folderName,
            Parents = new List<string>() { parentId },
            MimeType = "application/vnd.google-apps.folder"
        }).Execute();
        return newFolder.Id;
    }

    public static string FindFileInFolder(DriveService service, string filename, string folderId)
    {
        try
        {
            var fileList = service.Files.List();
            fileList.Q = "'" + folderId + "' in parents and name='" + filename + "' and trashed=false";
            fileList.Fields = "files(id,name)";
            var files = fileList.Execute();
            return files.Files.Count > 0 ? files.Files[0].Id : null;
        }
        catch { return null; }
    }

    public static string GetMimeType(string fileName)
    {
        string ext = Path.GetExtension(fileName).ToLower();
        if (ext == ".pdf") return "application/pdf";
        if (ext == ".doc") return "application/msword";
        if (ext == ".docx") return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
        if (ext == ".xls") return "application/vnd.ms-excel";
        if (ext == ".xlsx") return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
        if (ext == ".ppt") return "application/vnd.ms-powerpoint";
        if (ext == ".pptx") return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
        if (ext == ".jpg" || ext == ".jpeg") return "image/jpeg";
        if (ext == ".png") return "image/png";
        if (ext == ".gif") return "image/gif";
        if (ext == ".txt") return "text/plain";
        if (ext == ".zip") return "application/zip";
        return "application/octet-stream";
    }
}
