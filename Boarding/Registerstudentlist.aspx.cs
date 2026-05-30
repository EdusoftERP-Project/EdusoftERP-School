using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Globalization;
using System.IO;
using System.Text;

public partial class Boarding_Registerstudentlist : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserName"] == null)
        {
            Response.Redirect("~/frmlogin.aspx", false);
            return;
        }

    }
    [WebMethod]
    public static string DisplayData(string StartDate, string EndDate)
    {
        string qry = "";
        string result = "";
        string condition = "";
        OperationClass op = new OperationClass();
        DataTable dt = new DataTable();
        Boarding_Registerstudentlist br = new Boarding_Registerstudentlist();
        DateTime datestart = new DateTime();
        DateTime dateend = new DateTime();
        string date = StartDate + "-" + EndDate;
        HttpContext.Current.Session["date"] = date;

        if (StartDate != "" && EndDate == "")
        {

            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");
            condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')=0";

        }
        if (StartDate != "" && EndDate != "")
        {
            datestart = DateTime.ParseExact(StartDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            StartDate = datestart.ToString("MM/dd/yyyy");

            dateend = DateTime.ParseExact(EndDate, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            EndDate = dateend.ToString("MM/dd/yyyy");

            condition = condition + " and  DATEDIFF(d,convert(varchar,c.date,101),'" + StartDate + "')<=0 and DATEDIFF(d,convert(varchar,c.date,101),'" + EndDate + "')>=0";

        }

        qry = string.Format(@"select distinct ROW_NUMBER() OVER (ORDER BY a.name)as 'Sr.No', c.StudentCode as 'Student_Code',b.RoomNo,a.Name +'  '+ a.Father_Name +'  '+ a.Surname as 'Name',CONVERT(varchar,c.date,103)'Joining_Date',isnull(d.Self_Moblie_Number,0)as'Contact_No',convert(varchar,d.Birth_date,103) as 'DOB'
from tbladmissionfeemaster a,tblBoarding_HostelRegister c ,tblstudentmaster d ,tblBoarding_RoomMaster b where 
 lower(applicant_type)!='new' and isnull(iscancelled,0)=0 and a.Applicant_type=c.StudentCode and c.StudentCode=d.Student_Code and b.roomno=c.RoomNo  {0}", condition, Convert.ToInt32(HttpContext.Current.Session["Year"]));
        dt = op.GetTable4Command(qry);
        result = br.ConvertDataTableTojSonString(dt);
        HttpContext.Current.Session["dt1"] = dt;
        return result;
    }

    [WebMethod]
    public static string ViewFile()
    {
        try
        {
            //OperationClass operation = new OperationClass();
            DataTable dtadmission = (DataTable)HttpContext.Current.Session["dt1"];
            createhtmlRegisterStudentList(dtadmission, "StudentList", "Student List", 0);

        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }

    public static string createhtmlRegisterStudentList(DataTable dt, string FileName, string HearderName, Int32 MinusColumn)
    {
        try
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<font style='font-size:10.0pt; font-family:Calibri;'>");
            sb.Append("<BR><BR><BR>");
            sb.Append("<center><Table border='1' bgColor='#ffffff' borderColor='#000000' cellSpacing='0' cellPadding='0' style='font-size:10.0pt; font-family:Calibri; background:white; width:70%;'> <TR style='border:1px solid black;'>");
            Int32 columncount = dt.Columns.Count - MinusColumn;
            if (dt.Rows.Count <= 65536)
            {
                sb.Append("<TD style='border:1px solid black;' colspan='" + columncount + "'>");
                OperationClass operation = new OperationClass();
                string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");

                sb.Append("<div align='center' style='colour:#ffffff; border:1px solid black;'><font size='5px'>" + CollegeName + "</font></div>");

                sb.Append("<div align='center' style='width:100%; color:black; border:1px solid black;'><font size='5px'>" + HearderName + "</font></div>");



                sb.Append("</td></TR>");

                sb.Append("<tr style='border:1px solid black;'>");
                for (Int32 z = 0; z < columncount; z++)
                {
                    sb.Append("<Td style='border:1px solid black;' align='center'>");
                    sb.Append("<B>");
                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                foreach (DataRow row in dt.Rows)
                {
                    sb.Append("<TR style='border:1px solid black;'>");
                    for (int i = 0; i <= columncount - 1; i++)
                    {
                        sb.Append("<Td style='border:1px solid black;' align='center'>");
                        sb.Append(row[i].ToString());
                        sb.Append("</Td>");
                    }
                    sb.Append("</TR>");
                }
            }
            sb.Append("</Table></center>");
            sb.Append("</font>");
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/")))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/"));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/" + HttpContext.Current.Session["UserName"] + "/" + FileName + ".html"));
            if (ff.Exists)
                ff.Delete();
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;


        }
        catch (Exception ex)
        {
            throw ex;
        }
        return FileName + ".html";
    }
    public String ConvertDataTableTojSonString(DataTable dataTable)
    {
        System.Web.Script.Serialization.JavaScriptSerializer serializer =
               new System.Web.Script.Serialization.JavaScriptSerializer();

        List<Dictionary<String, Object>> tableRows = new List<Dictionary<String, Object>>();

        Dictionary<String, Object> row;

        foreach (DataRow dr in dataTable.Rows)
        {
            row = new Dictionary<String, Object>();
            foreach (DataColumn col in dataTable.Columns)
            {
                row.Add(col.ColumnName, dr[col]);
            }
            tableRows.Add(row);
        }
        return serializer.Serialize(tableRows);
    }
}