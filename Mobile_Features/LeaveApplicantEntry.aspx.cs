using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Web.Services;
using System.Globalization;
using System.Web.Configuration;
using System.IO;
using System.Text;
public partial class Reports_LeaveApplicantEntry : System.Web.UI.Page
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
    public static List<BusinessEntities> getdetails()
    {
        string details = "";
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        OperationClass operation = new OperationClass();
        try
        {
                DataTable dt = new DataTable();
                SqlConnection leader = new SqlConnection(WebConfigurationManager.ConnectionStrings["SqlCon"].ToString());          
                leader.Open();
                SqlCommand di_j = new SqlCommand("Arvind_GetleaveApplicantData", leader);
                di_j.CommandType = CommandType.StoredProcedure;
                di_j.Parameters.AddWithValue("@acadmic_year", Convert.ToInt32(HttpContext.Current.Session["Year"]));
                SqlDataAdapter da = new SqlDataAdapter(di_j);                
                da.Fill(dt);
                leader.Close();          
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow rows in dt.Rows)
                    {
                        BusinessEntities buss = new BusinessEntities();
                        buss.ID = Convert.ToInt32(rows["id"]);
                        buss.Date = Convert.ToString(rows["Date"]);
                        buss.Time = Convert.ToString(rows["Name"]);
                        buss.Subject = Convert.ToString(rows["day"]);
                        buss.School = Convert.ToString(rows["ReportingTo"]);
                        buss.AgencyName = Convert.ToString(rows["TaskHandoverTo"] == DBNull.Value ? "-" : rows["TaskHandoverTo"]);
                        buss.Name = Convert.ToString(rows["Subject"]);
                        buss.Classname = Convert.ToString(rows["Description"]);
                        buss._Confirm = Convert.ToString(rows["status"]);
                        buss.Status = Convert.ToString(rows["statusid"]);
                        ilist.Add(buss);
                    }                
            }
        }
        catch (Exception ex)
        {
        }
        return ilist;
    }



    [WebMethod]
    public static string Insertmoti(string Staffcode, string Status, string date)
    {
        string jaishreeram = "", moti = "";                    
        OperationClass operation = new OperationClass();
        DateTime sona = new DateTime();
        if (date != "null" && date != "" && date != "dd/MM/yyyy" && date != null)
        {
            sona = DateTime.ParseExact(date, "dd/MM/yyyy", DateTimeFormatInfo.InvariantInfo, DateTimeStyles.None);
            date = sona.ToString("MM/dd/yyyy");
        }
        else
        {
            date = null;
        }        
        try
        {
            moti = string.Format(@"if exists(select * from tblLeaveapplication where ID='{4}' and Acadmic_Year={2}) begin update tblLeaveapplication set ApprovedDate='{0}',Modified_on=getdate() ,status='{1}',Modified_by='{3}' where ID={4} and Acadmic_Year={2} select 100 end else begin select -100 end", date, Status, Convert.ToInt32(HttpContext.Current.Session["Year"]), Convert.ToInt32(HttpContext.Current.Session["UserID"]), Staffcode);
            jaishreeram = operation.ExecuteScalar4Command(moti);            
        }

        catch (Exception chal)
        {
            Console.WriteLine(chal.Message);
        }
        return jaishreeram;
    }
    [WebMethod]
    public static string viewfile(string ID)
    {
        try
        {
            OperationClass operation = new OperationClass();
            string moti = string.Format(@"select Convert(varchar,a.Created_on,103) as 'Date',Designation as 'Department',Emp_Name as Name,ReportingTo,Subject,Description,
Convert(varchar,start_Date,103) as 'start_Date',Convert(varchar,End_Date,103) as 'End_Date',TaskHandoverTo
from tblLeaveapplication as a left outer join tbl_HRStaffNew as b on a.Emp_id=b.Staff_ID and a.acadmic_year=b.acadmic_year where id={0} and acadmic_year={1}", ID, Convert.ToInt32(HttpContext.Current.Session["Year"]));
            DataTable heartbeat = operation.GetTable4Command(moti);
            //DataTable heartbeat = (DataTable)HttpContext.Current.Session["Moti"];
            Reports_LeaveApplicantEntry vrr = new Reports_LeaveApplicantEntry();

            vrr.createLeaveApplicationhtml(heartbeat, "LeaveApplication", "Leave Application", 0);


        }
        catch (Exception ex)
        {

            throw;
        }
        return "success";
    }
    public string MakeImageSrcData(string filename)
    {
        FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);
        byte[] filebytes = new byte[fs.Length];
        fs.Read(filebytes, 0, Convert.ToInt32(fs.Length));
        return "data:image/png;base64," +
          Convert.ToBase64String(filebytes, Base64FormattingOptions.None);
    }

    public void createLeaveApplicationhtml(System.Data.DataTable dt, string FileName, string HeaderName, Int32 MinusColumn)
    {
        try
        {           
            StringBuilder sb = new StringBuilder();
            sb.Append("<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.0 Transitional//EN\">");
            sb.Append("<BR>");
            string path = HttpContext.Current.Server.MapPath("../Images/Picture3.png");
            OperationClass operation = new OperationClass();
            string CollegeName = operation.ExecuteScalar4Command("select upper(CompanyName) from tblcompanymaster where Isselected=1");
            string address = operation.ExecuteScalar4Command("select upper(address) from tblcompanymaster where Isselected=1");            
            sb.Append("<Table align='center' style='font-size:10.0pt; font-family:Calibri;background:white; height: 600px; width: 425px; border-collapse: collapse; border: 1px solid black;'>");           
            sb.Append("<tr><td rowspan='2' style='width: 115px;height: 115px;'><img style='width: 100px; height: 100px;' src=\"" + Convert.ToString(operation.MakeImageSrcData(HttpContext.Current.Server.MapPath("../Images/Picture3.png"))) + "\"/></td><td colspan='3' style='text-align: center; font-size: 21px; height: 43px;' >" + CollegeName + "</td></tr><tr><td style='text-align: center; font-size: 16px; height: 43px;' colspan='3'>" + address + "</td></tr>");
            sb.Append("<tr><td align='center' colspan='4' style='font-size: 20px;height: 60px;'><u><b>" + HeaderName + "</b></u></td></tr>");
            sb.Append("<tr><td style='width:8px; height: 1px;  padding-left: 40px;'>Date:</td><td style='width: 85px;'>" + dt.Rows[0]["Date"] + "</td><td align='right' style='width:110px'>Department:</td><td colspan='2' align='left' style='width:20px'>" + dt.Rows[0]["Department"] + "</td></tr>");            
            sb.Append("<tr><td style='width:8px; height: 1px; padding-left: 40px;'>Name:</td><td colspan='3'>" + dt.Rows[0]["Name"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td colspan='6' style='height: 1px; padding-left: 40px;text-align:justify;text-justify:inter-word;white-space: nowrap;overflow: hidden;'>Reporting To:-" + dt.Rows[0]["ReportingTo"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td colspan='6' style='padding-left: 40px; height;text-align:justify;text-justify:inter-word;white-space: nowrap;overflow: hidden;'>Reason For leave:-" + dt.Rows[0]["Subject"].ToString().ToUpper() + "</td></tr>");
            sb.Append("<tr><td colspan='2' style='padding-left: 40px; height: 1px;'>Respected Sir/Madam,</td></tr>");
            sb.Append("<tr><td colspan='4' style='padding-left: 40px; height: 1px;'>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;I am writing to you to let you know that i have an " + dt.Rows[0]["Description"].ToString().ToUpper() + "</td></tr>");
            //sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;'>_________________________________________due</td></tr>");
            sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;text-align:justify;text-justify:inter-word;white-space: nowrap;overflow: hidden;'> to which i will not be able to come to the office from " + dt.Rows[0]["start_Date"].ToString().ToUpper() + " to " + dt.Rows[0]["End_Date"].ToString().ToUpper() + "</td></tr>");
            //sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;'> date:__________to____________.</td></tr>");
            sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;text-align:justify;text-justify:inter-word;white-space: nowrap;overflow: hidden;'>i have discussed and delegated my task to " + dt.Rows[0]["TaskHandoverTo"].ToString().ToUpper() + "</td></tr>");
            //sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;'>______________________ &amp; have imstructed </td></tr>");
            sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;text-align:justify;text-justify:inter-word;white-space: nowrap;overflow: hidden;'>them to call me for any help during my absence. </td></tr>");
            sb.Append("<tr><td colspan='4' style='height: 1px; padding-left: 40px;text-align:justify;text-justify:inter-word;white-space: nowrap;overflow: hidden;'>i will be obliged if you consider mmy application for approval.</td></tr>");            
            sb.Append("<tr><td style='width:8px;  padding-left: 40px;'>Yours Sincerely,</td><td align='center' colspan='6'>Approved by</td></tr>");
            sb.Append("</table>");
           
            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();            
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception d)
        {

        }
    }
}