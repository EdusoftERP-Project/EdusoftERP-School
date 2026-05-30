using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services;

public partial class Master_LocationMaster : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie myCookie = Request.Cookies["myCookie"];

        if (myCookie == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        Session["UserName"] = myCookie["UName"];
        Session["acadmicyear"] = myCookie["AC"];
        Session["UserID"] = myCookie["UI"];
        Session["Name"] = myCookie["Name"];
        Session["GroupID"] = myCookie["GroupID"];
        Session["GroupName"] = myCookie["GroupName"];
        Session["Year"] = myCookie["Year"];
        Session["Sname"] = myCookie["Sname"];
        Session["trust"] = myCookie["trust"];
        Session["Access"] = myCookie["Access"];
    }

    [WebMethod]
    public static string SaveLocationDetails(string locationName, string sts, string mode, string id)
    {
        try
        {
            OperationClass op = new OperationClass();

            string safeLocation = locationName.Replace("'", "''");
            string userId = Convert.ToString(HttpContext.Current.Session["UserID"]);

            string sql = "";

            if (mode == "1")
            {
                sql = string.Format(@"
                    IF NOT EXISTS (
                        SELECT 1 FROM tbl_LocationMaster
                        WHERE Location_Name = '{0}'
                    )
                    BEGIN
                        INSERT INTO tbl_LocationMaster
                            (Location_Name, STS, Created_On, Created_By, Modified_On, Modified_By)
                        VALUES
                            ('{0}', {1}, GETDATE(), {2}, NULL, NULL)
                        SELECT 100
                    END
                    ELSE
                        SELECT 333",
                    safeLocation, sts, userId);
            }
            else
            {
                sql = string.Format(@"
                    IF NOT EXISTS (
                        SELECT 1 FROM tbl_LocationMaster
                        WHERE Location_Name = '{0}' AND Location_ID <> {1}
                    )
                    BEGIN
                        UPDATE tbl_LocationMaster
                        SET Location_Name = '{0}',
                            STS = {2},
                            Modified_On = GETDATE(),
                            Modified_By = {3}
                        WHERE Location_ID = {1}
                        SELECT 50
                    END
                    ELSE
                        SELECT 333",
                    safeLocation, id, sts, userId);
            }

            return op.ExecuteScalar4Command(sql);
        }
        catch
        {
            return "Error";
        }
    }

    [WebMethod]
    public static string DeleteLocationDetails(string ID)
    {
        try
        {
            OperationClass op = new OperationClass();
            string sql = "DELETE FROM tbl_LocationMaster WHERE Location_ID = " + ID;
            op.ExecuteScalar4Command(sql);
            return "1";
        }
        catch
        {
            return "0";
        }
    }

    [WebMethod]
    public static List<LocationDetails> GetExistingLocationDetails(string ID)
    {
        List<LocationDetails> list = new List<LocationDetails>();
        OperationClass op = new OperationClass();

        try
        {
            string sql = "";

            if (ID == "0")
            {
                sql = @"
                    SELECT 
                        Location_ID,
                        ISNULL(Location_Name, '') AS Location_Name,
                        ISNULL(CAST(STS AS INT), 0) AS STS
                    FROM tbl_LocationMaster
                    ORDER BY Location_ID DESC";
            }
            else
            {
                sql = "SELECT Location_ID, ISNULL(Location_Name, '') AS Location_Name, ISNULL(CAST(STS AS INT), 0) AS STS " +
                      "FROM tbl_LocationMaster WHERE Location_ID = " + ID + " ORDER BY Location_ID DESC";
            }

            DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt1"] = dt;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new LocationDetails
                {
                    Location_ID = Convert.ToInt32(row["Location_ID"]),
                    Location_Name = Convert.ToString(row["Location_Name"]),
                    STS = Convert.ToString(row["STS"]),
                    STS_Text = Convert.ToString(row["STS"]) == "1" ? "Active" : "Inactive"
                });
            }
        }
        catch
        {
        }

        return list;
    }

    public class LocationDetails
    {
        public int Location_ID { get; set; }
        public string Location_Name { get; set; }
        public string STS { get; set; }
        public string STS_Text { get; set; }
    }

    [WebMethod]
    public static void ViewFile()
    {
        if (HttpContext.Current.Session["UserName"] == null)
        {
            HttpContext.Current.Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

        try
        {
            DataTable dt = HttpContext.Current.Session["dt1"] as DataTable;
            if (dt == null) return;

            Master_LocationMaster page = new Master_LocationMaster();
            page.CreateDisplay(dt, "LocationReport", "Location Report", 0);
        }
        catch
        {
        }
    }

    public void CreateDisplay(DataTable dt, string fileName, string headerName, int minusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            string schoolName = operation.ExecuteScalar4Command("SELECT UPPER(CompanyName) FROM tblcompanymaster WHERE Isselected=1");
            string address = operation.ExecuteScalar4Command("SELECT UPPER(Address) FROM tblcompanymaster WHERE Isselected=1");

            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML><html><head><meta charset='utf-8'></head><body>");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<table><tr><td style='font-family:Book Antiqua;'>Printed By : ")
              .Append(HttpContext.Current.Session["Name"])
              .Append("&nbsp; Printed On : ")
              .Append(DateTime.Today.ToString("dd-MM-yyyy"))
              .Append("</td></tr></table>");

            sb.Append("<table><tr><td style='font-weight:bold; font-family:Book Antiqua;' align='center'>")
              .Append("<span style='font-size:150%;'>")
              .Append(schoolName)
              .Append("</span><br>")
              .Append(address)
              .Append("</td></tr></table>");

            sb.Append("<table border='1' style='width:75%;border-collapse:collapse;border-color:black;text-transform:capitalize;'>");
            sb.Append("<tr><th>Sr No.</th><th>Location Name</th><th>Status</th></tr>");

            int sr = 1;
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>")
                  .Append("<td>").Append(sr++).Append("</td>")
                  .Append("<td>").Append(row["Location_Name"]).Append("</td>")
                  .Append("<td>").Append(Convert.ToString(row["STS"]) == "1" ? "Active" : "Inactive").Append("</td>")
                  .Append("</tr>");
            }

            sb.Append("</table></font></body></html>");

            string userDir = HttpContext.Current.Server.MapPath("../reportfiles/" + Convert.ToString(HttpContext.Current.Session["UserName"]));
            if (!Directory.Exists(userDir))
                Directory.CreateDirectory(userDir);

            File.WriteAllText(HttpContext.Current.Server.MapPath("../reportfiles/" + fileName + ".html"), sb.ToString());
            File.WriteAllText(Path.Combine(userDir, fileName + ".html"), sb.ToString());
        }
        catch
        {
        }
    }
}