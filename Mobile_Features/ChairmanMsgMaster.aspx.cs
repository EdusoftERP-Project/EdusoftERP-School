using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Services;
using System.IO;

public partial class Master_ChairmanMsgMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];
        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
        }
        else
        {
            Session["UserID"] = myCookie["UI"];
        }
    }

    // Changed from BusinessEntities list to list of anonymous objects with Id, Code, Imagepath
    [WebMethod]
    public static List<object> GetExistingBoardDetails()
    {
        List<object> list = new List<object>();
        OperationClass op = new OperationClass();

        try
        {
            string sql = "SELECT TOP 4 ID, Message, PhotoPath FROM tblChairmanMsg ORDER BY ID ASC";
            DataTable dt = op.GetTable4Command(sql);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new
                {
                    Id = Convert.ToInt32(row["ID"]),
                    Code = Convert.ToString(row["Message"]),
                    Imagepath = Convert.ToString(row["PhotoPath"])
                });
            }
        }
        catch
        {
            // Handle errors or log as needed
            return null;
        }

        return list;
    }

    [WebMethod]
    public static string UploadImage()
    {
        try
        {
            HttpContext context = HttpContext.Current;
            if (context.Request.Files.Count > 0)
            {
                var file = context.Request.Files[0];
                string fileName = Path.GetFileName(file.FileName);
                string savePath = context.Server.MapPath("~/Images/Student/" + fileName);
                file.SaveAs(savePath);
                return fileName; // Return file name only
            }
            return "";
        }
        catch (Exception ex)
        {
            // Log error if needed
            return "";
        }
    }


    [WebMethod]
    public static object GetMessageById(int id)
    {
        OperationClass op = new OperationClass();
        try
        {
            DataTable dt = op.GetTable4Command("SELECT ID, Message, PhotoPath FROM tblChairmanMsg WHERE ID = " + id);
            if (dt != null && dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new
                {
                    Id = Convert.ToInt32(row["ID"]),
                    Code = Convert.ToString(row["Message"]),
                    Imagepath = Convert.ToString(row["PhotoPath"])
                };
            }
        }
        catch
        {
            return null;
        }

        return null;
    }


    [WebMethod]
    public static string InsertupdateBoardDetails(int id, string message, string photoPath)
    {
        OperationClass op = new OperationClass();

        if (string.IsNullOrWhiteSpace(message))
            return "Error";

        message = message.Replace("'", "''");
        photoPath = (photoPath ?? "").Replace("'", "''");

        int userId = Convert.ToInt32(HttpContext.Current.Session["UserID"]);

        try
        {
            string sql;

            if (id > 0)
            {
                sql = string.Format(
                    "UPDATE tblChairmanMsg SET Message = '{0}', PhotoPath = '{1}', Modified_on = GETDATE(), modified_by = {2} WHERE ID = {3}",
                    message, photoPath, userId, id);
            }
            else
            {
                int count = Convert.ToInt32(op.ExecuteScalar4Command("SELECT COUNT(*) FROM tblChairmanMsg"));
                if (count >= 4)
                    return "LimitReached";

                sql = string.Format(
                    "INSERT INTO tblChairmanMsg (Message, PhotoPath, created_on, created_by) VALUES ('{0}', '{1}', GETDATE(), {2})",
                    message, photoPath, userId);
            }

            op.ExecuteScalar4Command(sql);
            return "Success";
        }
        catch
        {
            return "Error";
        }
    }

    [WebMethod]
    public static string DeleteBoardDetails(int id)
    {
        OperationClass op = new OperationClass();

        try
        {
            string sql = string.Format("DELETE FROM tblChairmanMsg WHERE ID = {0}", id);
            op.ExecuteScalar4Command(sql);
            return "Deleted";
        }
        catch
        {
            return "Error";
        }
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
    //        string strFileName = Path.GetFileName(context.Request.Files[0].FileName);//IMG_0004.jpg
    //        string strExtension = Path.GetExtension(context.Request.Files[0].FileName).ToLower();
    //        string strSaveLocation = Dname + "\\" + strFileName;
    //        context.Request.Files[0].SaveAs(strSaveLocation);

    //        context.Session["FilePath"] = strSaveLocation;
    //        context.Session["FileName"] = strFileName;

    //        strResponse = "success";
    //    }
    //    catch (Exception ex)
    //    {

    //    }

    //    context.Response.ContentType = "text/plain";
    //    context.Response.Write(strResponse);

    //}
}
