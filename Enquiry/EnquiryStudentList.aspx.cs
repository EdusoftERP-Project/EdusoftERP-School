using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Services;

public partial class ENQUIRY_EnquiryStudentList : System.Web.UI.Page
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

    [WebMethod]
    public static List<BusinessEntities> GetExistingDetails(string startdate, string enddate)
    {
        string condition = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        DataTable dt = new DataTable();
        OperationClass op = new OperationClass();

        try
        {
            HttpContext.Current.Session["stdate"] = startdate;
            HttpContext.Current.Session["endate"] = enddate;

            DateTime datefrom;
            DateTime dateto;

            if (!string.IsNullOrEmpty(startdate) && string.IsNullOrEmpty(enddate))
            {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                condition = " AND CONVERT(date,[Date]) = '" + datefrom.ToString("yyyy-MM-dd") + "' ";
            }
            else if (!string.IsNullOrEmpty(startdate) && !string.IsNullOrEmpty(enddate))
            {
                datefrom = DateTime.ParseExact(startdate, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                dateto = DateTime.ParseExact(enddate, "dd/MM/yyyy", CultureInfo.InvariantCulture);

                condition = " AND CONVERT(date,[Date]) BETWEEN '"
                            + datefrom.ToString("yyyy-MM-dd") + "' AND '"
                            + dateto.ToString("yyyy-MM-dd") + "' ";
            }

            string query = string.Format(@"
            SELECT Enq_Id,
                   ISNULL(CONVERT(varchar,[Date],103),'') AS Date,
                   Stu_Name,
                   Stu_Surname,
                   CASE 
                       WHEN Gender = '1' THEN 'BOY'
                       WHEN Gender = '2' THEN 'GIRL'
                       ELSE Gender
                   END AS Gender,
                   UPPER(Stu_Standard) AS Stu_Standard,
                   CONVERT(varchar,Stu_DOB,103) AS Stu_DOB,
                   Stu_School,
                   Stu_Age,
                   Father_Name,
                   Stu_ContactNo,
                   Aria,
                   Stu_Comment,
                   Reference,
                   CASE 
				   WHEN AdmissionConfirm = '1' THEN 'Admission' 
				   WHEN AdmissionConfirm = '2' THEN 'Rejected'
				   ELSE 'Open' END AS Status
            FROM EnquiryRegistration
            WHERE acadmic_year = {0} {1}
            ORDER BY [Date] ASC",
                Convert.ToInt32(HttpContext.Current.Session["Year"]),
                condition);

            dt = op.GetTable4Command(query);

            if (dt.Rows.Count > 0)
            {
                HttpContext.Current.Session["EnquiryStudentlist"] = dt;

                foreach (DataRow dr in dt.Rows)
                {
                    BusinessEntities bs = new BusinessEntities();
                    bs.EnqDate = Convert.ToString(dr["Date"]);
                    bs.EnyStuName = Convert.ToString(dr["Stu_Name"]).ToUpper();
                    bs.Stu_Surname = Convert.ToString(dr["Stu_Surname"]).ToUpper();
                    bs.Stdand = Convert.ToString(dr["Stu_Standard"]).ToUpper();
                    bs.Gender = Convert.ToString(dr["Gender"]).ToUpper();
                    bs.StuDob = Convert.ToString(dr["Stu_DOB"]);
                    bs.StuSchool = Convert.ToString(dr["Stu_School"]).ToUpper();
                    bs.StuAge = dr["Stu_Age"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Stu_Age"]);
                    bs.ParentName = Convert.ToString(dr["Father_Name"]).ToUpper();
                    bs.ContactNo = Convert.ToString(dr["Stu_ContactNo"]);
                    bs.StuAddress = Convert.ToString(dr["Aria"]).ToUpper();
                    bs.StuComment = Convert.ToString(dr["Stu_Comment"]).ToUpper();
                    bs.Reference = Convert.ToString(dr["Reference"]).ToUpper();
                    bs.Confirm = Convert.ToString(dr["Status"]).ToUpper();
                    ilist.Add(bs);
                }
            }
        }
        catch (Exception)
        {
            return null;
        }

        return ilist;
    }

    [WebMethod]
    public static void ViewFile()
    {
        try
        {
            ENQUIRY_EnquiryStudentList pr = new ENQUIRY_EnquiryStudentList();
            DataTable dtenquiry = (DataTable)HttpContext.Current.Session["EnquiryStudentlist"];
            pr.createhtml(dtenquiry, "EnquiryStudentList", "Enquiry Student List Report", 0);
        }
        catch (Exception)
        {
            throw;
        }
    }

    public void createhtml(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            OperationClass operation = new OperationClass();
            StringBuilder sb = new StringBuilder();
            string startdate = (string)HttpContext.Current.Session["stdate"];
            string enddate = (string)HttpContext.Current.Session["endate"];

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:11.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            sb.Append("<Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:11.0pt; font-family:Calibri; background:white; margin:0px auto;'> <TR>");

            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD colspan='" + (dt.Columns.Count + 1) + "'>");

                string SchoolName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
                string Address = operation.ExecuteScalar4Command("select upper(Address) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='width:100%; font-size:21px; font-weight:bold; font-family:book-antiqua;'>" + SchoolName + "</div>");
                sb.Append("<div align='center' style='width:100%; font-size:15px; font-weight:bold; font-family:book-antiqua;'>" + Address + "</div>");
                sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>" + HearderName + " : " + startdate + " -" + enddate + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");

                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td align='center' style='font-weight:bold;'><B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B></Td>");
                }

                sb.Append("</TR>");

                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR>");
                    sb.Append("<Td align='center'>" + count + "</td>");

                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td align='left'>");
                        sb.Append(row[i].ToString() == "" ? " " : row[i].ToString());
                        sb.Append("</Td>");
                    }

                    count++;
                    sb.Append("</TR>");
                }
            }

            sb.Append("</Table>");
            sb.Append("</font>");

            string userFolder = HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]);
            if (!Directory.Exists(userFolder))
                Directory.CreateDirectory(userFolder);

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");

            if (ff.Exists) ff.Delete();
            if (ff1.Exists) ff1.Delete();

            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);

            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
        }
        catch (Exception)
        {
        }
    }
}