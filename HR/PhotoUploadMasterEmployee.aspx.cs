using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.Data.Common;
using System.IO;
using System.Text;
using System.Reflection;
using Microsoft.Office.Interop.Word;
using PdfToImage;

public partial class Master_PhotoUploadMasterEmployee : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["UserName"] == null)
        //{
        //    Response.Redirect("~/frmlogin.aspx", false);
        //    return;
        //}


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
        }
    }

    [WebMethod]
    public static List<BusinessEntities> GetFeeReceipt(string empname, string checkbtn)  //1
    {
        OperationClass operation = new OperationClass();
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            string condition = "", orderClause = "";

            if (empname != "")
            {
                if (empname.ToLower() != "yyy")
                {
                    condition = condition + " and c.Staff_ID='" + empname.Trim() + "'";
                }
                orderClause = "  order by Name asc";
            }

            string sqsladmission = "";           
            if (checkbtn == "1")
            {
                sqsladmission = string.Format(@"
        SELECT DISTINCT a.Name, c.Staff_ID, c.imagepath, c.Designation, c.ContactNo
        FROM tbl_HRInterviewMasternew a
        LEFT OUTER JOIN tbl_HRstaffnew c ON c.Staff_ID = a.Id
        INNER JOIN tbl_HRstaffnew ON a.Id = c.Staff_ID
        WHERE c.imagepath IS NULL
          AND ISNULL(c.iscancelled, 0) != 1
          AND c.CancelledDate IS NULL
          AND c.acadmic_year = '{0}' {1}
        ORDER BY c.Staff_ID ASC",
                    Convert.ToString(HttpContext.Current.Session["Year"]), condition
                );
            }
            else
            {
                sqsladmission = string.Format(@"
        SELECT DISTINCT a.Name, c.Staff_ID, c.imagepath, c.Designation, c.ContactNo
        FROM tbl_HRInterviewMasternew a
        LEFT OUTER JOIN tbl_HRstaffnew c ON c.Staff_ID = a.Id
        INNER JOIN tbl_HRstaffnew ON a.Id = c.Staff_ID
        WHERE c.imagepath IS NOT NULL
          AND ISNULL(c.iscancelled, 0) != 1
          AND c.CancelledDate IS NULL
          AND  c.acadmic_year = '{0}' {1}
        ORDER BY c.Staff_ID ASC",
                    Convert.ToString(HttpContext.Current.Session["Year"]),condition
                );
            }


            System.Data.DataTable dtadmission = operation.GetTable4Command(sqsladmission);
            if (dtadmission.Rows.Count > 0)
            {
                HttpContext.Current.Session["dt"] = dtadmission;
                // decimal GrandBalanceFee = 0;
                foreach (DataRow row in dtadmission.Rows)
                {
                    BusinessEntities bussiness = new BusinessEntities();
                    bussiness.Name = Convert.ToString(row["Name"]);
                    //bussiness.Semester = Convert.ToString(row["DOB"]);
                    bussiness.StudentCode = Convert.ToString(row["Staff_ID"]);

                    bussiness.Destination = Convert.ToString(row["Designation"]);
                    bussiness.ContactNo = Convert.ToString(row["ContactNo"]);


                    bussiness.Imagepath = Convert.ToString(row["imagepath"]);
                    ilist.Add(bussiness);
                }
            }
        }
        catch (Exception ex)
        {
            return null;
        }
        return ilist;
    }

    [WebMethod]
    public static string InsertupdateDetails(List<string> ilist)
    {
        string strResult = ""; string strupdate = ""; string strResult1 = "";
        OperationClass operationclass = new OperationClass();

        if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
            operationclass.AcadmicYear();
        try
        {
            string insertstatement = "";

            insertstatement = string.Format(@"if exists(select distinct Staff_ID from tbl_HRstaffnew where  
            Staff_ID='{0}' ) begin update tbl_HRstaffnew set imagepath='{1}' where  
            Staff_ID='{0}' select 100 end else select 50", ilist[0], ilist[1], Convert.ToInt32(HttpContext.Current.Session["year"]));

            strResult = operationclass.ExecuteScalar4Command(insertstatement);

        }
        catch (Exception es)
        {

        }
        return strResult;
    }


    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            System.Data.DataTable dtadmission = (System.Data.DataTable)HttpContext.Current.Session["dt"];
            createhtml(dtadmission, "UploadPhoto", "Upload Photo", 0);
        }
        catch (Exception ex)
        {

            throw;
        }

    }

    private static void createhtml(System.Data.DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            //Sets the table border, cell spacing, border color, font of the text, background, 
            //foreground, font height 

            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white;'> <TR style='border:1px solid black;'>");
            // Check not to increase number of records more than 65k according to excel,03 
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");
                Hashtable htEmpInformaiton = (Hashtable)HttpContext.Current.Session["BatchFor"];
                if (HttpContext.Current.Session["BatchFor"] != null)
                {
                    sb.Append("<tr style='border:1px solid black'><td colspan='26'style='border-right:0px;'>"); sb.Append("<div align='left' style='width:4  0%;'><font size='3px'><b>" + htEmpInformaiton["BatchFor"].ToString() + "</b><b> Div:" + htEmpInformaiton["div"].ToString() + "</b> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>" + htEmpInformaiton["MONTH"].ToString() + "</b></font></div>");
                }
                sb.Append("<tr style='border:1px solid black;'>");
                // Get DataTable Column's Header 
                //foreach (DataColumn column in dt.Columns)

                for (Int32 z = 0; z < columncount; z++)
                {
                    //Write in new column 
                    sb.Append("<Td style='border:1px solid black;'>");
                    //Get column headers  and make it as bold in excel columns 
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }

                sb.Append("</TR>");
                // Get DataTable Column's Row 
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/Admin/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/Admin/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".xls");
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + "/" + FileName + ".xls", false);
            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;


            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html");
            if (ff1.Exists)
                ff1.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/Admin/") + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
    }


    [WebMethod]
    public static List<string> GetempnameOnKeyEnter(string empname)
    {
        List<string> ilist = new List<string>();
        OperationClass opration = new OperationClass();
        try
        {
            //           string selectstatment = string.Format(@"SELECT distinct UPPER(b.Name) empname,a.Staff_ID
            //FROM tbl_HRstaffnew a , tbl_HRInterviewMasternew b where
            // b.Name like '%{0}%'  and a.Staff_ID=b.Id and  isnull(iscancelled,0)!=1 order by Staff_ID  ",
            //empname.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));

            string selectstatment = string.Format(@"SELECT DISTINCT UPPER(a.Name) empname, c.Staff_ID
        FROM tbl_HRInterviewMasternew a
        LEFT OUTER JOIN tbl_HRstaffnew c ON c.Staff_ID = a.Id
        INNER JOIN tbl_HRstaffnew ON a.Id = c.Staff_ID
        WHERE ISNULL(c.iscancelled, 0) != 1
          AND c.CancelledDate IS NULL
          AND c.acadmic_year = '{1}' and  a.Name like '%{0}%' ",
            empname.Trim(), Convert.ToInt32(HttpContext.Current.Session["Year"]));
            System.Data.DataTable dt = opration.GetTable4Command(selectstatment);

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow rows in dt.Rows)
                    ilist.Add(Convert.ToString(rows["Staff_ID"]) + "|" +
                       Convert.ToString(rows["empname"]));
                // Convert.ToString(rows["acadmic_year"]).ToUpper());

            }

        }
        catch (Exception ex)
        {

        }
        return ilist;
    }

}