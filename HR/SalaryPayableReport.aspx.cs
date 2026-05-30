using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Services;
using System.Text;
using System.IO;
using System.Data.SqlClient;
using System.Web.Configuration;

public partial class HR_SalaryPayableReport : System.Web.UI.Page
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
    public static List<BusinessEntities> GetAttendanceRecord(string Radioval, string month, string post, string Eid)
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {
            OperationClass moti = new OperationClass();
            string condition = "";
            string condition1 = "";
            string selectstatement = "";
            string TotalDays = "";
            System.Data.DataTable dt = new System.Data.DataTable();
            DataTable dtmain = new DataTable();

           // string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
           // string[] year = acadmicyear.Split('-');
            //acadmicyear = year[1];
            if (Convert.ToInt32(HttpContext.Current.Session["Year"]) == 0)
                moti.AcadmicYear();

            //condition += "and Datepart(MM,AttendenceDate)='" + month + "' ";

            if (month == "1" || month == "3" || month == "5" || month == "7" || month == "9" || month == "11")
            {
                TotalDays = "31";
            }
            else if (month == "4" || month == "6" || month == "8" || month == "10" || month == "12")
            {
                TotalDays ="30";
            }
            else if (month == "2")
            {
                TotalDays = "28";
            }
         
            if (post.ToUpper() != "YYY" && post.ToUpper() != "SELECT")
            {
                condition += "and b.Department='" + post + "'";
            }
            if (Eid.ToUpper() != "YYY" && Eid.ToUpper() != "SELECT")
            {
                condition += "and staff_id='" + Eid + "'";
            }

            if (Radioval == "1")
            {
                //coding by jaishreeram
                selectstatement = string.Format(@"select distinct staffcode  from tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRStaffnew c 
where a.staffcode=b.id and c.Staff_ID=b.id and isnull(c.iscancelled,0)!=1 and staffcode not in
 ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} 
and  SalaryMonth='{2}'
) {0}
", condition, Convert.ToString(HttpContext.Current.Session["Year"]), month);
                DataTable dt1 = moti.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and staffcode=" + dt1.Rows[z][0] + "";
                        //coding by jaishreeram
                        selectstatement = string.Format(@"select staffcode,C.NetSal,isnull(d.BalTotalLeave,0) BalTotalLeave,C.ProTax,
(Select count(AttendenceDate) from tblstaffattendence a,tbl_HRInterviewMasternew b 
where a.staffcode=b.id {0}{1})as TotalDays, 
(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b 
where Present='P' and a.staffcode=b.id {0}{1} )as PresentDays, 
(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b 
where Present='A' and a.staffcode=b.id {0}{1} )as AbsentDays,
isnull(BalTotalGranted,0) as BalTotalGranted,
b.Name,b.Post FROM tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRLeave d ,tbl_HRStaffSalary C where a.staffcode=b.id and
b.ID=d.StaffID AND A.staffcode = c.StaffSalaryId
--{0} 
{1} group by b.Name,b.Post,staffcode,BalTotalGranted,NetSal,BalTotalLeave,ProTax", condition, condition1, dt1.Rows[z][0].ToString());

                        dtmain = moti.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                //HttpContext.Current.Session["dt"] = dt;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        decimal debit = 0;
                        decimal Payble = 0;
                        BusinessEntities business = new BusinessEntities();
                        business.Applicant = Convert.ToString(row["staffcode"]);
                        business.SGPA3 = Convert.ToString(row["TotalDays"]);
                        business.ContactNo = TotalDays;
                        business.MotherOccupation = Convert.ToString(row["PresentDays"]);
                        business.MotherName = Convert.ToString(row["AbsentDays"]);
                        business.Name = Convert.ToString(row["Name"]);
                        business.FatherName = Convert.ToString(row["Post"]);
                        business.StudentCode = Convert.ToString(row["BalTotalGranted"]);
                        business.totalcardAmount = Convert.ToDecimal(row["BalTotalLeave"]==DBNull.Value ? 0 : row["BalTotalLeave"]);
                        business.Sector_Name = Convert.ToString(row["ProTax"]);

                        business.state = Convert.ToString(row["NetSal"]);
                        //business.SGPA3 = Convert.ToString(row["TotalLeave"]);
                        debit = (Convert.ToDecimal(row["NetSal"]) / Convert.ToDecimal(TotalDays)) * Convert.ToDecimal(row["TotalDays"]);
                        debit = Math.Round(debit, 2, MidpointRounding.AwayFromZero);
                        business.GrandPaid = debit;

                        Payble = (Convert.ToDecimal(row["NetSal"]) - debit);
                        Payble = Math.Round(Payble, 2, MidpointRounding.AwayFromZero);
                        business.GrandOther = Payble;
                        ilist.Add(business);
                    }
                }
    
            }

            else if (Radioval == "2")
            {
                //coding by jaishreeram
                selectstatement = string.Format(@"select distinct staffcode  from tblstaffattendence a,tbl_HRInterviewMasternew b,tbl_HRStaffnew c 
where a.staffcode=b.id and c.Staff_ID=b.id and isnull(c.iscancelled,0)!=1 and staffcode  in
 ( Select distinct StaffID from 
tbl_HRStaffSalaryReceipt where AcadmicYear={1} and 
SalaryMonth='{2}') {0}
", condition, Convert.ToString(HttpContext.Current.Session["Year"]), month);
                
                DataTable dt1 = moti.GetTable4Command(selectstatement);

                if (dt1.Rows.Count > 0)
                {
                    for (int z = 0; z < dt1.Rows.Count; z++)
                    {
                        condition1 = "and staffid=" + dt1.Rows[z][0] + "";
                        //coding by jaishreeram
                        #region
                        //                        selectstatement = string.Format(@"SELECT staffcode,C.NetSal,d.TotalLeave,C.ProTax,
//(Select count(AttendenceDate) from tblstaffattendence a,tbl_HRInterviewMasternew b where a.staffcode=b.id {0} {1})as TotalDays, 
//(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b where Present='P' and a.staffcode=b.id {0} {1} )as PresentDays, 
//(select count(Present) from tblstaffattendence a,tbl_HRInterviewMasternew b where Present='A' and a.staffcode=b.id {0} {1} )as AbsentDays,
//isnull(BalTotalGranted,0) as BalTotalGranted,
//b.Name,b.Post,e.Granted FROM tblstaffattendence a,tbl_HRInterviewMasternew b,--tbl_HRAppliedLeave c,
//tbl_HRLeave d,tbl_HRStaffSalaryReceipt e 
//where a.staffcode=b.id and b.ID=d.StaffID and b.Id=e.StaffID
                        //{0} {1} group by b.Name,b.Post,staffcode,BalTotalGranted,Granted", condition, condition1, dt1.Rows[z][0].ToString());
                        #endregion
                        selectstatement = string.Format(@"select distinct StaffID 'Staff ID',tbl_HRStaffNew.name 'Staff Name',Designation,TotalDays as 'Days',Present,Absent,HD_LATE'HD/Late',LeaveBalance,Granted,TotalPayDay,NetPayble as 'Salary',
TotalDeduct,PT,Payble 
from tbl_HRStaffSalaryReceipt left join tbl_HRStaffNew on staffid=Staff_ID and AcadmicYear=AcadmicYear where SalaryMonth={0} 
and AcadmicYear={2} {1} order by StaffID", month, condition1, Convert.ToString(HttpContext.Current.Session["Year"]));

                        dtmain = moti.GetTable4Command(selectstatement);
                        dt.Merge(dtmain);
                    }
                }

                //HttpContext.Current.Session["dt"] = dt;
                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {                       
                        BusinessEntities business = new BusinessEntities();
                        business.Applicant = Convert.ToString(row["Staff ID"]);
                        business.Name = Convert.ToString(row["Staff Name"]);
                        business.Destination = Convert.ToString(row["Designation"]);
                        business.SGPA3 = Convert.ToString(row["Days"]);                       
                        business.MotherOccupation = Convert.ToString(row["Present"]);
                        business.MotherName = Convert.ToString(row["Absent"]);
                        business.StudentCode = Convert.ToString(row["HD/Late"]);
                        business.FatherName = Convert.ToString(row["LeaveBalance"]);
                        business.AccountNo = Convert.ToString(row["Granted"]);
                        business.Sector_Name = Convert.ToString(row["TotalPayDay"]);
                        business.state = Convert.ToString(row["Salary"]);
                        business.Total_Workbook = Convert.ToString(row["TotalDeduct"]);
                        business.page = Convert.ToString(row["PT"]);
                        business.Paper1 = Convert.ToString(row["Payble"]);                        
                        ilist.Add(business);
                    }
                }

            }
            HttpContext.Current.Session["StaffPaybleReportdt"] = dt;


            }
        catch
        {
        }

        return ilist; 
    }
    [WebMethod]
    public static void CreatePayble(string Month, string post, string Eid, string Date)  
    {
        string strResult = string.Empty;
        List<BusinessEntities> ilist = new List<BusinessEntities>();
        try
        {          
            string acadmicyear = HttpContext.Current.Session["acadmicyear"].ToString();
            string[] year = acadmicyear.Split('-');
            acadmicyear = year[0];
            DataTable dt = new System.Data.DataTable();       
            dt = (DataTable)HttpContext.Current.Session["StaffPaybleReportdt"];
            CreateHTML_Payble(dt, Month, acadmicyear); 
            }
        catch
        {
        }

    }


    public static void CreateHTML_Payble(DataTable dt,string Month,string acadmicyear)
    {
        StringBuilder sb = new StringBuilder();
        try
        {
            string FileName = "StaffPaybleReport";
            int MinusColumn = 0;
            OperationClass operation = new OperationClass();           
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
                sb.Append("<div align='center' style='width:100%;font-weight:bold; font-family:book-antiqua; color:red'><font size='3px'>Salary Payable For Month of : " + Month + " -" + acadmicyear + "</font></div>");

                sb.Append("</td></TR><TR>");
                sb.Append("<Td align='center' style='font-weight:bold;'><B>Sr. No.</B></Td>");
                for (Int32 z = 0; z < columncount; z++)
                {

                    sb.Append("<Td align='center' style='font-weight:bold;'>");
                    sb.Append("<B>");

                    sb.Append(dt.Columns[z].ColumnName);
                    sb.Append("</B>");
                    sb.Append("</Td>");
                }
                sb.Append("</TR>");
                // Get DataTable Column's Row 
                int count = 1;
                foreach (DataRow row in dt.Rows)
                {
                    //Write in new row 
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

            if (!Directory.Exists(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"])))
                Directory.CreateDirectory(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]));

            FileInfo ff = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls");
            FileInfo ff1 = new FileInfo(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html");
            if (ff.Exists)
                ff.Delete();
            if (ff1.Exists)
                ff1.Delete();

            //StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".xls", false);
            StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + FileName + ".html", false);
            StreamWriter sw1 = new StreamWriter(HttpContext.Current.Server.MapPath("../reportfiles/") + Convert.ToString(HttpContext.Current.Session["UserName"]) + "/" + FileName + ".html", false);
            sw.WriteLine(sb);
            sw.Close();

            sw1.WriteLine(sb);
            sw1.Close();
            sb = null;
        }
        catch (Exception m)
        {

        }

    }
}