using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Services;
using System.IO;
public partial class Master_BoardMaster : System.Web.UI.Page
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
            string UName = myCookie["UName"].ToString();
            string AC = myCookie["AC"].ToString();

            string UI = myCookie["UI"].ToString();
            string Name = myCookie["Name"].ToString();
            string GroupID = myCookie["GroupID"].ToString();
            string GroupName = myCookie["GroupName"].ToString();
            string Year = myCookie["Year"].ToString();
            string Sname = myCookie["Sname"].ToString();
            string trust = myCookie["trust"].ToString();
            string Access = myCookie["Access"].ToString();


            //Yes userId is found. Mission accomplished.
            HttpContext.Current.Session["UserName"] = UName;
            HttpContext.Current.Session["acadmicyear"] = AC;

            HttpContext.Current.Session["UserID"] = UI;
            HttpContext.Current.Session["Name"] = Name;
            HttpContext.Current.Session["GroupID"] = GroupID;
            HttpContext.Current.Session["GroupName"] = GroupName;
            HttpContext.Current.Session["Year"] = Year;
            HttpContext.Current.Session["Sname"] = Sname;
            HttpContext.Current.Session["trust"] = trust;
            HttpContext.Current.Session["Access"] = Access;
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
            string sql = "SELECT TOP 4 ID, Message, PhotoPath FROM tblPrincipleMsg ORDER BY ID ASC";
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
            DataTable dt = op.GetTable4Command("SELECT ID, Message, PhotoPath FROM tblPrincipleMsg WHERE ID = " + id);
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
                    "UPDATE tblPrincipleMsg SET Message = '{0}', PhotoPath = '{1}', Modified_on = GETDATE(), modified_by = {2} WHERE ID = {3}",
                    message, photoPath, userId, id);
            }
            else
            {
                int count = Convert.ToInt32(op.ExecuteScalar4Command("SELECT COUNT(*) FROM tblPrincipleMsg"));
                if (count >= 4)
                    return "LimitReached";

                sql = string.Format(
                    "INSERT INTO tblPrincipleMsg (Message, PhotoPath, created_on, created_by) VALUES ('{0}', '{1}', GETDATE(), {2})",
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
            string sql = string.Format("DELETE FROM tblPrincipleMsg WHERE ID = {0}", id);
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
