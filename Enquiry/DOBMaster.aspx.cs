using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services;

public partial class Master_DOBMaster : System.Web.UI.Page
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
    public static string SaveDOBDetails(string startDate, string endDate, string mode, string id, string standard, string batch, string standardid)
    {
        try
        {
            OperationClass op = new OperationClass();

            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                op.AcadmicYear();

            DateTime sdt = DateTime.ParseExact(startDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            DateTime edt = DateTime.ParseExact(endDate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

            string startSql = sdt.ToString("MM/dd/yyyy");
            string endSql = edt.ToString("MM/dd/yyyy");
            string userId = Convert.ToString(HttpContext.Current.Session["UserID"]);
            int year = Convert.ToInt32(HttpContext.Current.Session["Year"]);

            string safeStandard = standard.Replace("'", "''");

            string sql;

            if (mode == "1")
            {
                sql = string.Format(@"
                    IF NOT EXISTS (
                        SELECT 1 FROM tblDOBMaster
                        WHERE AcademicYear = {0} AND Class = '{1}'
                    )
                    BEGIN
                        INSERT INTO tblDOBMaster
                            (StartDate, EndDate, Created_On, Created_By, AcademicYear, Class, Class_id)
                        VALUES
                            ('{2}', '{3}', GETDATE(), {4}, {0}, '{1}','{5}')
                        SELECT 100
                    END
                    ELSE
                        SELECT 333",
                    year, safeStandard, startSql, endSql, userId, standardid);
            }
            else
            {
                sql = string.Format(@"
                    IF EXISTS (
                        SELECT 1 FROM tblDOBMaster
                        WHERE ID = {0} AND AcademicYear = {1} AND Class = '{2}'
                    )
                    BEGIN
                        UPDATE tblDOBMaster
                        SET StartDate = '{3}',
                            EndDate = '{4}',
                            Modified_On = GETDATE(),
                            Modified_By = {5},
                            AcademicYear = {1},
                            Class = '{2}',
                            Class_id = '{5}'
                        WHERE ID = {0}
                        SELECT 50
                    END
                    ELSE
                        SELECT 333",
                    id, year, safeStandard, startSql, endSql, userId, standardid);
            }

            return op.ExecuteScalar4Command(sql);
        }
        catch
        {
            return "Error";
        }
    }

    [WebMethod]
    public static string DeleteDOBDetails(string ID)
    {
        try
        {
            OperationClass op = new OperationClass();
            string sql = "DELETE FROM tblDOBMaster WHERE ID=" + ID;
            op.ExecuteScalar4Command(sql);
            return "1";
        }
        catch
        {
            return "0";
        }
    }

    [WebMethod]
    public static List<DOBDetails> GetExistingBatchDetails(string ID)
    {
        List<DOBDetails> list = new List<DOBDetails>();
        OperationClass op = new OperationClass();

        try
        {
            string sql;

            if (ID == "0")
            {
                sql = string.Format(@"
            SELECT distinct
                d.ID,
                ISNULL(c.BatchCode, '') AS BatchCode,
                ISNULL(d.class, '') AS class,
                CONVERT(VARCHAR, d.StartDate, 103) AS StartDate,
                CONVERT(VARCHAR, d.EndDate, 103) AS EndDate,a.seqence_no
            FROM tblDOBMaster d
            LEFT JOIN tblclassmaster c ON c.Class_Name = d.class and c.Acadmic_Year=d.AcademicYear 
			left join tblbatchmaster a on d.class=a.Batch_for and a.Acadmic_Year=d.AcademicYear 
            WHERE d.AcademicYear = {0}
            ORDER BY seqence_no,d.ID",
                    Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }
            else
            {
                sql = string.Format(@"
            SELECT distinct
                d.ID,
                ISNULL(c.BatchCode, '') AS BatchCode,
                ISNULL(d.class, '') AS class,
                CONVERT(VARCHAR, d.StartDate, 103) AS StartDate,
                CONVERT(VARCHAR, d.EndDate, 103) AS EndDate
            FROM tblDOBMaster d
            LEFT JOIN tblclassmaster c
                ON c.Class_Name = d.class and c.Acadmic_Year=d.AcademicYear 
			left join tblbatchmaster a on d.class=a.Batch_for and a.Acadmic_Year=d.AcademicYear 
            WHERE d.ID = {0} AND d.AcademicYear = {1} ORDER BY d.ID",
                    ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            }

            DataTable dt = op.GetTable4Command(sql);
            HttpContext.Current.Session["dt1"] = dt;

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new DOBDetails
                {
                    ID = Convert.ToInt32(row["ID"]),
                    BatchCode = Convert.ToString(row["BatchCode"]),
                    BatchFor = Convert.ToString(row["class"]),
                    UniformType = Convert.ToString(row["StartDate"]),
                    AadharNo = Convert.ToString(row["EndDate"])
                });
            }
        }
        catch
        {
        }

        return list;
    }

    public class DOBDetails
    {
        public int ID { get; set; }
        public string BatchCode { get; set; }
        public string BatchFor { get; set; }
        public string UniformType { get; set; }
        public string AadharNo { get; set; }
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

            Master_DOBMaster page = new Master_DOBMaster();
            page.CreateDisplay(dt, "DOBReport", "DOB Report", 0);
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
            sb.Append("<tr><th>Sr No.</th><th>Section</th><th>Class</th><th>Start Date</th><th>End Date</th></tr>");

            int sr = 1;
            foreach (DataRow row in dt.Rows)
            {
                sb.Append("<tr>")
                  .Append("<td>").Append(sr++).Append("</td>")
                  .Append("<td>").Append(row["BatchCode"]).Append("</td>")
                  .Append("<td>").Append(row["class"]).Append("</td>")
                  .Append("<td>").Append(row["StartDate"]).Append("</td>")
                  .Append("<td>").Append(row["EndDate"]).Append("</td>")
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

    [WebMethod]
    public static List<BusinessEntities> GetStandard(string BatchCode)
    {
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        string condition = "";
        if (BatchCode != "0")
        {
            condition = " and upper(b.BatchCode) = '" + BatchCode.Trim().ToUpper() + "' ";
        }
        else { }

        try
        {
            string sql = string.Format(@"SELECT CLASS_ID, Class_Name, Division
FROM (
    SELECT a.CLASS_ID, a.Class_Name, a.Division,
        ROW_NUMBER() OVER ( PARTITION BY a.Class_Name ORDER BY a.Division) AS rn,seqence_no
    FROM tblclassmaster a
    LEFT JOIN tblbatchmaster b  ON a.Acadmic_year = b.Acadmic_year  AND a.batchcode = b.batchcode AND a.class_name = b.batch_for
    WHERE a.acadmic_year ={1} {0}
) t
WHERE rn = 1
ORDER BY seqence_no,Division,CLASS_ID", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable dtstandard = operation.GetTable4Command(sql);
            for (int i = 0; i < dtstandard.Rows.Count; i++)
            {
                BusinessEntities business = new BusinessEntities();
                business.ClassFor = Convert.ToString(dtstandard.Rows[i]["Class_Name"]);
                business.Class = Convert.ToInt32(dtstandard.Rows[i]["CLASS_ID"]);
                ilist.Add(business);
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;


    }


}